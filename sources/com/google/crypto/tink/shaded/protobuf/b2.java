package com.google.crypto.tink.shaded.protobuf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b2 implements FieldSet.FieldDescriptorLite {
    public final Internal.EnumLiteMap a;
    public final int b;
    public final WireFormat.FieldType c;
    public final boolean d;
    public final boolean e;

    public b2(Internal.EnumLiteMap enumLiteMap, int i, WireFormat.FieldType fieldType, boolean z, boolean z2) {
        this.a = enumLiteMap;
        this.b = i;
        this.c = fieldType;
        this.d = z;
        this.e = z2;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.FieldSet.FieldDescriptorLite
    public final boolean a() {
        return this.d;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.FieldSet.FieldDescriptorLite
    public final WireFormat.FieldType c() {
        return this.c;
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        return this.b - ((b2) obj).b;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.FieldSet.FieldDescriptorLite
    public final GeneratedMessageLite.Builder d(MessageLite.Builder builder, MessageLite messageLite) {
        return ((GeneratedMessageLite.Builder) builder).mergeFrom((GeneratedMessageLite) messageLite);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.FieldSet.FieldDescriptorLite
    public final WireFormat.JavaType f() {
        return this.c.getJavaType();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.FieldSet.FieldDescriptorLite
    public final int getNumber() {
        return this.b;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.FieldSet.FieldDescriptorLite
    public final boolean isPacked() {
        return this.e;
    }
}
