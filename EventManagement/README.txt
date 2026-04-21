Fixture  : Resuable setup objects or holds shared objects for tests.

CollectionFixture<T> : Create Fixture once share it across multiple test classes and Dispose it after all tests finish.



How Provide test data for Theory in Xunit

1.InlineData => Data is written directly in the attribute. Simple,Easy to read, good for primitive values, cannot pass complex objects.

2.MemberData => Data comes from a method property .  can return complex objects, data resuable, more flexible.

3.ClassData => Test Data comes from a separate class.  best for large data sets , keep test file clean , reusable across tests.