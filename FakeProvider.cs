using System.Collections;
using Microsoft.AspNetCore.SignalR.Protocol;

class DataEnumerator : IEnumerable
{
  private FakeProvider _fakeProvider;

  public DataEnumerator(FakeProvider fakeProvider)
  {
    _fakeProvider = fakeProvider;
  }
  IEnumerator IEnumerable.GetEnumerator()
  {
    return this.GetEnumerator();
  }

  IEnumerator<string> GetEnumerator()
  {
    Console.WriteLine("================YIELD START================");
    var chunksCount = _fakeProvider.GetChunksCount();

    foreach (var _ in Enumerable.Range(0, chunksCount))
    {
      var chunk = _fakeProvider.GetChunk().Result;

      foreach (var item in chunk)
      {
        yield return item;
      }
    }

    Console.WriteLine("================YIELD FINISH================");
  }

}

class FakeProvider
{
  private int chunksCount = 5;
  public FakeProvider()
  {
  }

  public async Task<List<string>> GetAsync()
  {
    var result = new List<string>();

    foreach (var _ in Enumerable.Range(0, chunksCount))
    {
      var chunk = await GetChunk();
      result.AddRange(chunk);
    }

    return result;
  }

  public IEnumerable Enumerate()
  {
    Console.WriteLine($"================{nameof(Enumerate)} STARTED================");
    // foreach (var _ in Enumerable.Range(0, chunksCount))
    // {
    //   var chunk = GetChunk().Result;

    //   foreach (var item in chunk)
    //   {
    //     yield return item;
    //     Console.WriteLine($"================{nameof(Enumerate)} YIELDED================");
    //   }
    // }

    return new DataEnumerator(this);
  }

  public async Task<List<string>> GetAll()
  {
    Console.WriteLine($"================{nameof(GetAll)} STARTED================");
    List<string> result = new();

    foreach (var _ in Enumerable.Range(0, chunksCount))
    {
      var chunk = await GetChunk();

      result.AddRange(chunk);
    }

    Console.WriteLine($"================{nameof(GetAll)} FINISHED================");
    return result;
  }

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
