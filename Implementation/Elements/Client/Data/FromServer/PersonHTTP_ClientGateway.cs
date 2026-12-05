using CommonSolution.Gateways;

using ClientAndFrontServer;

using System.Text;
using System.Text.Json;
using ClientAndFrontServer.Transactions;
using CommonSolution.Entities;
using YamatoDaiwa.CSharpExtensions;
using YamatoDaiwa.CSharpExtensions.Exceptions;

namespace Client.Data.FromServer;


public class PersonHTTP_ClientGateway : PersonGateway
{

  private readonly HTTP_Client HTTP_Client = HTTP_Client.getSoleInstance();
  private readonly JsonSerializerOptions serializerOptions = new() { PropertyNamingPolicy = null };
  
  
  /* ━━━ Retrieving ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ */
  public override async System.Threading.Tasks.Task<Person[]> RetrieveAll()
  {

    HttpResponseMessage response = 
        await this.HTTP_Client.GetAsync(
          String.Format(PeopleTransactions.RetrievingOfAll.URN_PATH)
        );

    if (response.IsSuccessStatusCode)
    {
      return await response.Content.ReadExpectedToBeNonEmptyFromJsonAsync<Person[]>();
    }
    
    
    throw new DataRetrievingFailedException(
      "Failed to retrieve people.", 
      response,
      await DataRetrievingFailedException.TryToExtractResponseDataForLogging(response)
    );
    
  }
  
  public override async System.Threading.Tasks.Task<SelectionRetrieving.ResponseData> RetrieveSelection(
    SelectionRetrieving.RequestParameters? requestParameters
  )
  {
    
    HttpResponseMessage response = 
      
        await this.HTTP_Client.GetAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = PeopleTransactions.RetrievingOfSelection.URN_PATH,
              queryParameters = 
                  new Dictionary<string, object>().
                      SetPairIfValueIsNotNull(
                        PeopleTransactions.RetrievingOfSelection.QueryParameters.searchingByFullOrPartialNameOrItsSpell, 
                        requestParameters?.SearchingByFullOrPartialNameOrItsSpell
                      )
            }
          )
        );
    
    if (response.IsSuccessStatusCode)
    {
      return await response.Content.ReadExpectedToBeNonEmptyFromJsonAsync<PersonGateway.SelectionRetrieving.ResponseData>();
    }
    
    
    throw new DataRetrievingFailedException(
      "Failed to retrieve people selection.", 
      response,
      await DataRetrievingFailedException.TryToExtractResponseDataForLogging(response)
    );
    
  }
  
  /* ━━━ Adding ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ */
  public override async System.Threading.Tasks.Task<Person> Add(Adding.RequestData requestData)
  {
    
    HttpResponseMessage response = 
      
        await this.HTTP_Client.PostAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = PeopleTransactions.Adding.URN_PATH
            }
          ),
          new StringContent(
            JsonSerializer.Serialize(requestData, this.serializerOptions),
            Encoding.UTF8,
            "application/json"
          )
        );

    if (response.IsSuccessStatusCode)
    {
      return await response.Content.ReadExpectedToBeNonEmptyFromJsonAsync<Person>();
    }
    
    
    throw new DataSubmittingFailedException(
      "Failed add the new person.",
      response,
      await DataSubmittingFailedException.TryToExtractResponseDataForLogging(response)
    );
    
  }
  
  
  /* ━━━ Updating ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ */
  public override async System.Threading.Tasks.Task<CommonSolution.Entities.Person> Update(
    Updating.RequestData requestData
  )
  {
    
    HttpResponseMessage response = 
      
        await this.HTTP_Client.PutAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = PeopleTransactions.Updating.URN_PATH
            }
          ),
          new StringContent(
            JsonSerializer.Serialize(requestData, this.serializerOptions),
            Encoding.UTF8,
            "application/json"
          )
        );
    
    if (response.IsSuccessStatusCode)
    {
      return await response.Content.ReadExpectedToBeNonEmptyFromJsonAsync<CommonSolution.Entities.Person>();
    }

    
    throw new DataSubmittingFailedException(
      "Failed to update the person with ID \"{ requestData.ID }\".",
      response,
      await DataSubmittingFailedException.TryToExtractResponseDataForLogging(response)
    );
    
  }
  
  
  /* ━━━ Delete ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ */
  public override async System.Threading.Tasks.Task Delete(string targetPersonID)
  {
    
    HttpResponseMessage response =
    
        await this.HTTP_Client.DeleteAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = PeopleTransactions.Deleting.buildURN(targetPersonID)
            }
          )
        );

    if (!response.IsSuccessStatusCode) 
    {
      
      throw new DataSubmittingFailedException(
        $"Failed to delete person with ID \"{ targetPersonID }\".",
        response,
        await DataSubmittingFailedException.TryToExtractResponseDataForLogging(response)
      );
      
    }
    
  }

}