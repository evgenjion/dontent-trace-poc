using System.Collections;

class DataEmitter (ILogger<DataEmitter> _logger)
{
  private int chunksCount = 5;

  public Task<List<string>> GetChunk(int length = 500)
  {
    var rand = new Random();
    var data = new List<string>();
    var iterationSleep = 1;
    var everyN = 2;

    foreach (var i in Enumerable.Range(0, length))
    {
      if (i % everyN == 0) Thread.Sleep(iterationSleep);

      data.Add(rand.Next().ToString());
    }

    return Task.FromResult(data);
  }

  public int GetChunksCount()
  {
    return chunksCount;
  }
}

class DataEnumerator (DataEmitter _dataEmitter, ILogger<DataEnumerator> _logger) : IEnumerable
{
  IEnumerator IEnumerable.GetEnumerator()
  {
    return GetEnumerator();
  }

  IEnumerator<string> GetEnumerator()
  {
    _logger.LogDebug("================YIELD START================");
    var chunksCount = _dataEmitter.GetChunksCount();

    foreach (var _ in Enumerable.Range(0, chunksCount))
    {
      var chunk = _dataEmitter.GetChunk().Result;

      foreach (var item in chunk)
      {
        yield return item;
      }
    }
    _logger.LogDebug("================YIELD FINISH================");
  }

}

class FakeProvider (ILogger<FakeProvider> _logger, DataEmitter _dataEmitter, DataEnumerator _dataEnumerator)
{
  public async Task<List<string>> GetAsync()
  {
    var result = new List<string>();

    foreach (var _ in Enumerable.Range(0, _dataEmitter.GetChunksCount()))
    {
      var chunk = await _dataEmitter.GetChunk();
      result.AddRange(chunk);
    }

    return result;
  }

  public IEnumerable Enumerate()
  {
    _logger.LogDebug($"================{nameof(Enumerate)} STARTED================");

    // return new DataEnumerator(this);
    return _dataEnumerator;
  }

  public async Task<List<string>> GetAll()
  {
    _logger.LogDebug($"================{nameof(GetAll)} STARTED================");
    List<string> result = new();

    foreach (var _ in Enumerable.Range(0, _dataEmitter.GetChunksCount()))
    {
      var chunk = await _dataEmitter.GetChunk();

      result.AddRange(chunk);
    }

    _logger.LogDebug($"================{nameof(GetAll)} FINISHED================");
    return result;
  }

}
