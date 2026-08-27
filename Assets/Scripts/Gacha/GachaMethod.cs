using System;
using System.Collections.Generic;
using System.Net.Http;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GachaMethod
{
    //　UUID
    private string _uuid;
    public string Uuid => _uuid;
    //　sessionId
    private string _sessionId;
    public string SessionId => _sessionId;
    //　デッキ詳細リスト
    private List<DeckDetail> _decks = new List<DeckDetail>();
    public List<DeckDetail> Decks => _decks;
    //　ガチャIDリスト
    private List<int> _gachaIDs = new List<int>();
    public List<int> GachaIDs => _gachaIDs;
    //　カード情報
    private CardInfoMethod.CardInfo _cardInfo;
    public CardInfoMethod.CardInfo CardInfo => _cardInfo;


    /// <summary>
    /// UUIDの取得
    /// </summary>
    /// <returns></returns>
    public async UniTask GetUUID()
    {
        try
        {
            //　クライアントの生成
            using var client = new HttpClient();
            //　UUIDの取得
            var result = await client.GetAsync(CommonParams.URLGetUUID);
            //　responseの取得
            var response = await result.Content.ReadAsStringAsync();
            //　結果のJdonデータをクラスに変換
            var method = JsonUtility.FromJson<UUIDMethod>(response);
            //　取得した値からuuidを保存する
            _uuid = method.response.uuid;
        }
        //　どこかでエラーしたらここに来る
        catch (System.Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public async UniTask RegisterUUID(string userName)
    {
        try
        {
            //　POSTで渡すパラメータの設定
            var parameters = new Dictionary<string, string>()
            {
                { "uuid", _uuid },
                { "name", userName },
            };
            using var client = new HttpClient();
            await client.PostAsync(CommonParams.URLRegister, new FormUrlEncodedContent(parameters));
            //　ここは本来必要ないが、通信が終了したことを確認するために用意した
            Debug.Log("OK");
        }
        catch (System.Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public async UniTask GetSessionID()
    {
        try
        {
            var parameters = new Dictionary<string, string>()
            {
                { "uuid", _uuid },
            };
            using var client = new HttpClient();
            var result = await client.PostAsync(CommonParams.URLGetSession,
                                                new FormUrlEncodedContent(parameters));
            var response = await result.Content.ReadAsStringAsync();
            var method = JsonUtility.FromJson<SessionIDMethod>(response);
            _sessionId = method.response.session_id;
        }
        catch (System.Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public async UniTask GetDeckList()
    {
        try
        {
            //　ヘッダ情報を付加するGetコマンドを使用するときにはこのような設定になる
            var request = new HttpRequestMessage(HttpMethod.Get, CommonParams.URLGetLootBoxList);
            //　Authorizationはヘッダ情報として追加するのでこのような書式になる
            request.Headers.TryAddWithoutValidation("Authorization",
                                    CommonParams.GetAuthorization(_sessionId));
            using var client = new HttpClient();
            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();
            var method = JsonUtility.FromJson<DecksMethod>(response);
            _decks = method.response.decks;
        }
        catch (System.Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public async UniTask GetGachaID(string deckID)
    {
        try
        {
            _gachaIDs.Clear();

            using var client = new HttpClient();
            var url = CommonParams.URLDrawLootBox(deckID);

            //　HttpRequestMessageのインスタンスを作成
            using var request = new HttpRequestMessage(HttpMethod.Post, url);

            //　リクエストヘッダーの追加（複数設定可能）
            request.Headers.Add("Authorization", CommonParams.GetAuthorization(_sessionId));

            //　PostAsyncで送信
            using var response = await client.SendAsync(request);

            //　レスポンスの処理
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var method = JsonUtility.FromJson<GachaGetIDMethod>(content);
                _gachaIDs = method.response.card_ids;
            }
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public async UniTask GetGachaInfo(string cardId)
    {
        try
        {
            //　ヘッダ情報を付加するGetコマンドを使用するときにはこのような設定になる
            var request = new HttpRequestMessage(HttpMethod.Get, CommonParams.URLGetCardDetail(cardId));
            //　Authorizationはヘッダ情報として追加するのでこのような書式になる
            request.Headers.TryAddWithoutValidation("Authorization",
                                    CommonParams.GetAuthorization(_sessionId));
            using var client = new HttpClient();
            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();
            var method = JsonUtility.FromJson<CardInfoMethod>(response);
            _cardInfo = method.response;
        }
        catch (System.Exception e)
        {
            Debug.Log(e.Message);
        }
    }

    public async UniTask GetCardImage(string cardId, Action<Sprite> onSuccess)
    {
        try
        {
            using var client = new HttpClient();
            var url = CommonParams.URLGetImageData(cardId);

            //　HttpRequestMessageのインスタンスを作成
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            //
            request.Headers.Add("Authorization", CommonParams.GetAuthorization(_sessionId));

            //
            using var response = await client.SendAsync(request);

            //
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsByteArrayAsync();
                Texture2D texture = new Texture2D(2, 2);
                texture.LoadImage(content);
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                onSuccess?.Invoke(sprite);
            }
        }
        catch (System.Exception e)
        {
            Debug.Log(e.Message);
        }
    }
}