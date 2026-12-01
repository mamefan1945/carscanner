package com.google.crypto.tink.shaded.protobuf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f2 implements Internal.MapAdapter.Converter {
    public final /* synthetic */ Internal.EnumLiteMap a;
    public final /* synthetic */ Internal.EnumLite b;

    public f2(Internal.EnumLiteMap enumLiteMap, Internal.EnumLite enumLite) {
        this.a = enumLiteMap;
        this.b = enumLite;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.Internal.MapAdapter.Converter
    public final Internal.EnumLite a(Object obj) {
        Internal.EnumLite enumLiteA = this.a.a(((Integer) obj).intValue());
        return enumLiteA == null ? this.b : enumLiteA;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.Internal.MapAdapter.Converter
    public final Integer b(Object obj) {
        return Integer.valueOf(((Internal.EnumLite) obj).getNumber());
    }
}
