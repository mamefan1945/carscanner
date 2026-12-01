package com.google.crypto.tink.shaded.protobuf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u0 implements Internal.IntListAdapter.IntConverter {
    @Override // com.google.crypto.tink.shaded.protobuf.Internal.IntListAdapter.IntConverter
    public final DescriptorProtos.FieldOptions.OptionTargetType a(int i) {
        DescriptorProtos.FieldOptions.OptionTargetType optionTargetTypeForNumber = DescriptorProtos.FieldOptions.OptionTargetType.forNumber(i);
        return optionTargetTypeForNumber == null ? DescriptorProtos.FieldOptions.OptionTargetType.TARGET_TYPE_UNKNOWN : optionTargetTypeForNumber;
    }
}
