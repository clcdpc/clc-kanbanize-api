using Clc;
using Clc.Rest.Auth;
using Clc.Rest.Models;
using Clc.Rest;
using Clc.Kanbanize.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Newtonsoft.Json.Linq;

namespace Clc.Kanbanize
{
    public class KanbanizeApiClient : RestClient, IKanbanizeApiClient
    {
        private readonly string cardCreateApiKey;

        public KanbanizeApiClient(string url, string apiKey) : this(url, apiKey, null)
        {
        }

        public KanbanizeApiClient(string url, string apiKey, string cardCreateApiKey) : base(url)
        {
            Authenticator = new HeaderApiKeyAuthenticator(apiKey);
            this.cardCreateApiKey = cardCreateApiKey;
        }

        public KanbanizeApiClient(IKanbanizeApiClientSettings settings) : this(settings.Url, settings.ApiKey, settings.CardCreateApiKey)
        {

        }

        public override string PreDeserialize(string body)
        {
            // remove wrapping 'data' field so we can deserialize directly to lists
            if (body.StartsWith("{\"data\":"))
            {
                body = new string(body.Skip(8).ToArray());
                body = new string(body.Take(body.Length - 1).ToArray());
            }

            return body;
        }

        public IRestResponse<GetCardResponse> GetCard(int cardId) =>
            Get<GetCardResponse>($"/api/v2/cards/{cardId}");

        public IRestResponse<IEnumerable<Comment>> GetComments(int cardId) =>
            Get<IEnumerable<Comment>>($"/api/v2/cards/{cardId}/comments");

        public IRestResponse<Comment> AddComment(int cardId, string text) =>
            Post<Comment>($"/api/v2/cards/{cardId}/comments", body: new { text });

        public IRestResponse<Workspace[]> GetWorkspaces() =>
            Get<Workspace[]>("/api/v2/workspaces");

        public IRestResponse<CustomField[]> GetCustomFields() =>
            Get<CustomField[]>("/api/v2/customFields");

        public IRestResponse<Team[]> GetTeams() =>
            Get<Team[]>("/api/v2/teams");

        public IRestResponse<List<Board>> GetBoards() =>
            Get<List<Board>>("/api/v2/boards");

        public IRestResponse<AddStickerResponse> AddSticker(int cardId, int sticker_id) =>
            Post<AddStickerResponse>($"/api/v2/cards/{cardId}/stickers", body: new { sticker_id, if_not_present = 0 });

        public IRestResponse<GetBoardStickersResponse[]> GetBoardStickers(int boardId) =>
            Get<GetBoardStickersResponse[]>($"/api/v2/boards/{boardId}/stickers");

        public IRestResponse<Sticker[]> GetStickers() =>
            Get<Sticker[]>($"/api/v2/stickers");

        public IRestResponse<List<CreateCardResult>> CreateCard(NewCardRequest newCardRequest)
        {
            var request = new RestRequest(HttpMethod.Post, "/api/v2/cards", body: newCardRequest);
            if (!string.IsNullOrWhiteSpace(cardCreateApiKey))
            {
                request.Authenticator = new HeaderApiKeyAuthenticator(cardCreateApiKey);
            }

            return Execute<List<CreateCardResult>>(request);
        }

        public IRestResponse<string> UpdateCard(int cardId, UpdateCardRequest request) =>
            Patch<string>($"/api/v2/cards/{cardId}", body: request);

        public IRestResponse<BoardStructure> GetBoardStructure(int boardId) =>
            Get<BoardStructure>($"/api/v2/boards/{boardId}/currentStructure");

        public IRestResponse<List<BoardCardType>> GetBoardCardTypes(int boardId) =>
            Get<List<BoardCardType>>($"/api/v2/boards/{boardId}/cardTypes");

        public IRestResponse<List<CustomCardType>> GetCardTypes() =>
            Get<List<CustomCardType>>($"/api/v2/cardTypes");

        public IRestResponse<KanbanizeUser[]> GetUsers() =>
            Get<KanbanizeUser[]>("/api/v2/users");

        public IRestResponse<Tag[]> GetTags() =>
            Get<Tag[]>("/api/v2/tags");

        public IRestResponse<bool> BlockCard(int cardId, int blockReasonId, string blockMessage) =>
            Put<bool>($"/api/v2/cards/{cardId}/blockReason", body: new BlockCardRequest(blockMessage, blockReasonId, DateTime.Now.ToString("yyyy-MM-dd"), cardId));

        public IRestResponse<bool> UnblockCard(int cardId) =>
            Delete<bool>($"/api/v2/cards/{cardId}/blockReason");

        public IRestResponse<bool> AddCardCustomField(int cardId, int fieldId, string value) =>
            Put<bool>($"/api/v2/cards/{cardId}/customFields/{fieldId}", body: new { value });
        public IRestResponse<StringValue> GetCardCustomField(int cardId, int fieldId) =>
            Get<StringValue>($"/api/v2/cards/{cardId}/customFields/{fieldId}");
        public IRestResponse<IEnumerable<CustomField>> GetCardCustomFields(int cardId) =>
            Get<IEnumerable<CustomField>>($"/api/v2/cards/{cardId}/customFields");
    }

    public interface IKanbanizeApiClientSettings
    {
        public string Url { get; set; }
        public string ApiKey { get; set; }
        public string CardCreateApiKey { get; set; }
    }

    public class KanbanizeApiClientSettings : IKanbanizeApiClientSettings
    {
        public string Url { get; set; }
        public string ApiKey { get; set; }
        public string CardCreateApiKey { get; set; }
    }
}
