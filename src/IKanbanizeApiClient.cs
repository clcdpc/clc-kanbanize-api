using Clc.Rest;
using Clc.Kanbanize.Models;
using System;
using System.Collections.Generic;

namespace Clc.Kanbanize
{
    public interface IKanbanizeApiClient
    {
        IRestResponse<GetCardResponse> GetCard(int cardId);
        IRestResponse<IEnumerable<Comment>> GetComments(int cardId);
        IRestResponse<Workspace[]> GetWorkspaces();
        IRestResponse<CustomField[]> GetCustomFields();
        IRestResponse<Team[]> GetTeams();
        IRestResponse<List<Board>> GetBoards();
        IRestResponse<AddStickerResponse> AddSticker(int cardId, int sticker_id);
        IRestResponse<GetBoardStickersResponse[]> GetBoardStickers(int boardId);
        IRestResponse<Sticker[]> GetStickers();
        IRestResponse<List<CreateCardResult>> CreateCard(NewCardRequest request);
        IRestResponse<string> UpdateCard(int cardId, UpdateCardRequest request);
        IRestResponse<BoardStructure> GetBoardStructure(int boardId);
        IRestResponse<List<BoardCardType>> GetBoardCardTypes(int boardId);
        IRestResponse<List<CustomCardType>> GetCardTypes();
        IRestResponse<KanbanizeUser[]> GetUsers();
        IRestResponse<Tag[]> GetTags();
        IRestResponse<bool> BlockCard(int cardId, int blockReasonId, string blockMessage);
        IRestResponse<bool> UnblockCard(int cardId);
        IRestResponse<Comment> AddComment(int cardId, string text);
        IRestResponse<bool> AddCardCustomField(int cardId, int fieldid, string value) =>
            throw new NotSupportedException("This client does not implement card custom fields.");
        IRestResponse<StringValue> GetCardCustomField(int cardId, int fieldId) =>
            throw new NotSupportedException("This client does not implement card custom fields.");
        IRestResponse<IEnumerable<CustomField>> GetCardCustomFields(int cardId) =>
            throw new NotSupportedException("This client does not implement card custom fields.");
    }
}
