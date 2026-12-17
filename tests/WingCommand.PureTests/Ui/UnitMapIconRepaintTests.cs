using System;
using Xunit;

namespace WingCommand.PureTests
{
    public class UnitMapIconRepaintTests
    {
        private class BaseIcon
        {
            public virtual void UpdateColor() { }
        }

        private class CurrentIcon : BaseIcon
        {
            public override void UpdateColor() { }
        }

        private class LegacyIcon : BaseIcon
        {
            private void UnitMapIcon_UpdateColor() { }
        }

        private class BothNames : CurrentIcon
        {
            public override void UpdateColor() { }
            public void UnitMapIcon_UpdateColor() { }
        }

        private class InheritedOnly : BaseIcon { }

        [Theory]
        [InlineData(typeof(CurrentIcon), "UpdateColor")]
        [InlineData(typeof(LegacyIcon), "UnitMapIcon_UpdateColor")]
        [InlineData(typeof(BothNames), "UpdateColor")]
        public void ResolvesDeclaredUnitRepaint(Type iconType, string expectedName)
        {
            var method = UnitMapIconRepaint.Resolve(iconType);
            Assert.Equal(iconType, method.DeclaringType);
            Assert.Equal(expectedName, method.Name);
            Assert.Equal(typeof(void), method.ReturnType);
            Assert.Empty(method.GetParameters());
        }

        [Fact]
        public void RejectsInheritedBaseRepaint()
        {
            Assert.Throws<MissingMethodException>(() => UnitMapIconRepaint.Resolve(typeof(InheritedOnly)));
        }
    }
}
