package com.google.crypto.tink.shaded.protobuf;

import defpackage.t31;
import java.util.AbstractMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MapEntryLite<K, V> {
    public final q2 a;
    public final Object b;
    public final Object c;

    public MapEntryLite(WireFormat.FieldType fieldType, Object obj, WireFormat.FieldType fieldType2, Object obj2) {
        this.a = new q2(fieldType, obj, fieldType2, obj2);
        this.b = obj;
        this.c = obj2;
    }

    public static int a(q2 q2Var, Object obj, Object obj2) {
        return FieldSet.b(q2Var.keyType, 1, obj) + FieldSet.b(q2Var.valueType, 2, obj2);
    }

    public static Object b(CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite, WireFormat.FieldType fieldType, Object obj) {
        int i = p2.a[fieldType.ordinal()];
        if (i == 1) {
            MessageLite.Builder builder = ((MessageLite) obj).toBuilder();
            codedInputStream.readMessage(builder, extensionRegistryLite);
            return builder.buildPartial();
        }
        if (i == 2) {
            return Integer.valueOf(codedInputStream.readEnum());
        }
        if (i != 3) {
            return FieldSet.readPrimitiveField(codedInputStream, fieldType, true);
        }
        t31.b("Groups are not allowed in maps.");
        return null;
    }

    public static void c(CodedOutputStream codedOutputStream, q2 q2Var, Object obj, Object obj2) {
        FieldSet.i(codedOutputStream, q2Var.keyType, 1, obj);
        FieldSet.i(codedOutputStream, q2Var.valueType, 2, obj2);
    }

    public static <K, V> MapEntryLite<K, V> newDefaultInstance(WireFormat.FieldType fieldType, K k, WireFormat.FieldType fieldType2, V v) {
        return new MapEntryLite<>(fieldType, k, fieldType2, v);
    }

    public static <K, V> Map.Entry<K, V> parseEntry(CodedInputStream codedInputStream, q2 q2Var, ExtensionRegistryLite extensionRegistryLite) {
        Object objB = q2Var.defaultKey;
        Object objB2 = q2Var.defaultValue;
        while (true) {
            int tag = codedInputStream.readTag();
            if (tag == 0) {
                break;
            }
            if (tag == (q2Var.keyType.getWireType() | 8)) {
                objB = b(codedInputStream, extensionRegistryLite, q2Var.keyType, objB);
            } else if (tag == (q2Var.valueType.getWireType() | 16)) {
                objB2 = b(codedInputStream, extensionRegistryLite, q2Var.valueType, objB2);
            } else if (!codedInputStream.skipField(tag)) {
                break;
            }
        }
        return new AbstractMap.SimpleImmutableEntry(objB, objB2);
    }

    public int computeMessageSize(int i, K k, V v) {
        int iComputeTagSize = CodedOutputStream.computeTagSize(i);
        int iA = a(this.a, k, v);
        return CodedOutputStream.computeUInt32SizeNoTag(iA) + iA + iComputeTagSize;
    }

    public K getKey() {
        return (K) this.b;
    }

    public V getValue() {
        return (V) this.c;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void parseInto(MapFieldLite<K, V> mapFieldLite, CodedInputStream codedInputStream, ExtensionRegistryLite extensionRegistryLite) {
        int iPushLimit = codedInputStream.pushLimit(codedInputStream.readRawVarint32());
        q2 q2Var = this.a;
        Object objB = q2Var.defaultKey;
        Object objB2 = q2Var.defaultValue;
        while (true) {
            int tag = codedInputStream.readTag();
            if (tag == 0) {
                break;
            }
            if (tag == (q2Var.keyType.getWireType() | 8)) {
                objB = b(codedInputStream, extensionRegistryLite, q2Var.keyType, objB);
            } else if (tag == (q2Var.valueType.getWireType() | 16)) {
                objB2 = b(codedInputStream, extensionRegistryLite, q2Var.valueType, objB2);
            } else if (!codedInputStream.skipField(tag)) {
                break;
            }
        }
        codedInputStream.checkLastTagWas(0);
        codedInputStream.popLimit(iPushLimit);
        mapFieldLite.put(objB, objB2);
    }

    public void serializeTo(CodedOutputStream codedOutputStream, int i, K k, V v) {
        codedOutputStream.writeTag(i, 2);
        q2 q2Var = this.a;
        codedOutputStream.writeUInt32NoTag(a(q2Var, k, v));
        c(codedOutputStream, q2Var, k, v);
    }

    public Map.Entry<K, V> parseEntry(ByteString byteString, ExtensionRegistryLite extensionRegistryLite) {
        return parseEntry(byteString.newCodedInput(), this.a, extensionRegistryLite);
    }
}
