using CommonSolution.Gateways.Task;

using ClientAndFrontServer;
using ClientAndFrontServer.Transactions.Task;

using YamatoDaiwa.CSharpExtensions;
using YamatoDaiwa.CSharpExtensions.Exceptions;

namespace Client.Data.FromServer;


public class TaskHTTP_ClientGateway : TaskGateway
{
  
  private readonly HTTP_Client HTTP_Client = HTTP_Client.getSoleInstance();
  private readonly System.Text.Json.JsonSerializerOptions serializerOptions = new() { PropertyNamingPolicy = null };
  
  
  /* ━━━ Retrieving ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ */
  public override async System.Threading.Tasks.Task<TaskGateway.SelectionRetrieving.ResponseData> RetrieveSelection(
    TaskGateway.SelectionRetrieving.RequestParameters requestParameters
  )
  {
    
    HttpResponseMessage response = 
      
        await this.HTTP_Client.GetAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = TasksTransactions.RetrievingOfSelection.URN_PATH,
              queryParameters = 
                  new Dictionary<string, object>().
                      SetPair(
                        TasksTransactions.RetrievingOfSelection.QueryParameters.ForcedFiltering.
                            ProgressStatus.FULL_QUALIFIED_NAME,requestParameters.forcedFiltering.progressStatus
                      ).
                      SetPairIfValueIsNotNull(
                        TasksTransactions.RetrievingOfSelection.QueryParameters.OptionalFiltering.
                            StartingDate.FULL_QUALIFIED_NAME,
                        requestParameters.optionalFiltering?.startingDate
                      ).
                      SetPairIfValueIsNotNull(
                        TasksTransactions.RetrievingOfSelection.QueryParameters.OptionalFiltering.
                            EndingDate.FULL_QUALIFIED_NAME, 
                        requestParameters.optionalFiltering?.endingDate
                      ).
                      SetPairIfValueIsNotNull(
                        TasksTransactions.RetrievingOfSelection.QueryParameters.OptionalFiltering.
                            SearchingByFullOrPartialTitleOrDescription.FULL_QUALIFIED_NAME, 
                        requestParameters.optionalFiltering?.searchingByFullOrPartialTitleOrDescription
                      )
            }
          )
        );
    
    if (response.IsSuccessStatusCode)
    {
      return await response.Content.ReadExpectedToBeNonEmptyFromJsonAsync<TaskGateway.SelectionRetrieving.ResponseData>();
    }

    
    throw new DataRetrievingFailedException(
      "Failed to retrieve tasks selection.", 
      response,
      await DataRetrievingFailedException.TryToExtractResponseDataForLogging(response)
    );

  }
  
  
  /* ━━━ Adding ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ */
  public override async System.Threading.Tasks.Task<CommonSolution.Entities.Task.Task> Add(
    TaskGateway.Adding.RequestData requestData
  )
  {
    
    HttpResponseMessage response = 
      
        await this.HTTP_Client.PostAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = TasksTransactions.Adding.URN_PATH
            }
          ),
          new StringContent(
            System.Text.Json.JsonSerializer.Serialize(requestData, this.serializerOptions),
            System.Text.Encoding.UTF8,
            "application/json"
          )
        );

    if (response.IsSuccessStatusCode)
    {
      return await response.Content.ReadExpectedToBeNonEmptyFromJsonAsync<CommonSolution.Entities.Task.Task>();
    }
    
    
    throw new DataSubmittingFailedException(
      "Failed add the new task.",
      response,
      await DataSubmittingFailedException.TryToExtractResponseDataForLogging(response)
    );
    
  }
  
  
  /* ━━━ Updating ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ */
  public override async System.Threading.Tasks.Task<CommonSolution.Entities.Task.Task> Update(
    Updating.RequestData requestData
  )
  {
    
    HttpResponseMessage response = 
      
        await this.HTTP_Client.PutAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = TasksTransactions.Updating.URN_PATH
            }
          ),
          new StringContent(
            System.Text.Json.JsonSerializer.Serialize(requestData, this.serializerOptions),
            System.Text.Encoding.UTF8,
            "application/json"
          )
        );
    
    if (response.IsSuccessStatusCode)
    {
      return await response.Content.ReadExpectedToBeNonEmptyFromJsonAsync<CommonSolution.Entities.Task.Task>();
    }

    
    throw new DataSubmittingFailedException(
      "Failed to update the task with ID \"{ requestData.ID }\".",
      response,
      await DataSubmittingFailedException.TryToExtractResponseDataForLogging(response)
    );
    
  }
  
  public override async Task ToggleCompletion(string targetTaskID)
  {
    
    HttpResponseMessage response = 
      
        await this.HTTP_Client.PatchAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = TasksTransactions.TogglingCompletion.buildURN(targetTaskID)
            }
          ),
          null
        );
    
    if (!response.IsSuccessStatusCode)
    {
      
      throw new DataSubmittingFailedException(
        $"Failed to update the completion status of task with \"{ targetTaskID }\".",
        response,
        await DataSubmittingFailedException.TryToExtractResponseDataForLogging(response)
      );
      
    }
    
  }

  
  /* ━━━ Delete ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ */
  public override async Task Delete(string targetTaskID)
  {
    
    HttpResponseMessage response = 
      
        await this.HTTP_Client.DeleteAsync(
          URI_Builder.Build(
            new URI_Builder.SourceData
            {
              origin = ClientToFrontServerConnection.ORIGIN,
              path = TasksTransactions.Deleting.buildURN(targetTaskID)
            }
          )
        );

    if (!response.IsSuccessStatusCode)
    {
     
      throw new DataSubmittingFailedException(
        $"Failed to delete task with ID \"{ targetTaskID }\".",
        response,
        await DataSubmittingFailedException.TryToExtractResponseDataForLogging(response)
      );
      
    }
    
  }
  
}