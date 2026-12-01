package com.google.crypto.tink.shaded.protobuf;

import defpackage.jg2;
import defpackage.jj1;
import defpackage.t31;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WireFormat {
    public static final int WIRETYPE_END_GROUP = 4;
    public static final int WIRETYPE_FIXED32 = 5;
    public static final int WIRETYPE_FIXED64 = 1;
    public static final int WIRETYPE_LENGTH_DELIMITED = 2;
    public static final int WIRETYPE_START_GROUP = 3;
    public static final int WIRETYPE_VARINT = 0;

    /* JADX WARN: Enum visitor error
    jadx.core.utils.exceptions.JadxRuntimeException: Init of enum field 'INT64' uses external variables
    	at jadx.core.dex.visitors.EnumVisitor.createEnumFieldByConstructor(EnumVisitor.java:485)
    	at jadx.core.dex.visitors.EnumVisitor.processEnumFieldByRegister(EnumVisitor.java:422)
    	at jadx.core.dex.visitors.EnumVisitor.extractEnumFieldsFromFilledArray(EnumVisitor.java:351)
    	at jadx.core.dex.visitors.EnumVisitor.extractEnumFieldsFromInsn(EnumVisitor.java:284)
    	at jadx.core.dex.visitors.EnumVisitor.convertToEnum(EnumVisitor.java:153)
    	at jadx.core.dex.visitors.EnumVisitor.visit(EnumVisitor.java:102)
     */
    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class FieldType {
        public static final FieldType BOOL;
        public static final FieldType BYTES;
        public static final FieldType DOUBLE;
        public static final FieldType ENUM;
        public static final FieldType FIXED32;
        public static final FieldType FIXED64;
        public static final FieldType FLOAT;
        public static final FieldType GROUP;
        public static final FieldType INT32;
        public static final FieldType INT64;
        public static final FieldType MESSAGE;
        public static final FieldType SFIXED32;
        public static final FieldType SFIXED64;
        public static final FieldType SINT32;
        public static final FieldType SINT64;
        public static final FieldType STRING;
        public static final FieldType UINT32;
        public static final FieldType UINT64;
        public static final /* synthetic */ FieldType[] c;
        public final JavaType a;
        public final byte b;

        static {
            FieldType fieldType = new FieldType("DOUBLE", 0, JavaType.DOUBLE, 1);
            DOUBLE = fieldType;
            FieldType fieldType2 = new FieldType("FLOAT", 1, JavaType.FLOAT, 5);
            FLOAT = fieldType2;
            JavaType javaType = JavaType.LONG;
            FieldType fieldType3 = new FieldType("INT64", 2, javaType, 0);
            INT64 = fieldType3;
            FieldType fieldType4 = new FieldType("UINT64", 3, javaType, 0);
            UINT64 = fieldType4;
            JavaType javaType2 = JavaType.INT;
            FieldType fieldType5 = new FieldType("INT32", 4, javaType2, 0);
            INT32 = fieldType5;
            FieldType fieldType6 = new FieldType("FIXED64", 5, javaType, 1);
            FIXED64 = fieldType6;
            FieldType fieldType7 = new FieldType("FIXED32", 6, javaType2, 5);
            FIXED32 = fieldType7;
            FieldType fieldType8 = new FieldType("BOOL", 7, JavaType.BOOLEAN, 0);
            BOOL = fieldType8;
            u3 u3Var = new u3("STRING", 8, JavaType.STRING, 2);
            STRING = u3Var;
            JavaType javaType3 = JavaType.MESSAGE;
            v3 v3Var = new v3("GROUP", 9, javaType3, 3);
            GROUP = v3Var;
            w3 w3Var = new w3("MESSAGE", 10, javaType3, 2);
            MESSAGE = w3Var;
            x3 x3Var = new x3("BYTES", 11, JavaType.BYTE_STRING, 2);
            BYTES = x3Var;
            FieldType fieldType9 = new FieldType("UINT32", 12, javaType2, 0);
            UINT32 = fieldType9;
            FieldType fieldType10 = new FieldType("ENUM", 13, JavaType.ENUM, 0);
            ENUM = fieldType10;
            FieldType fieldType11 = new FieldType("SFIXED32", 14, javaType2, 5);
            SFIXED32 = fieldType11;
            FieldType fieldType12 = new FieldType("SFIXED64", 15, javaType, 1);
            SFIXED64 = fieldType12;
            FieldType fieldType13 = new FieldType("SINT32", 16, javaType2, 0);
            SINT32 = fieldType13;
            FieldType fieldType14 = new FieldType("SINT64", 17, javaType, 0);
            SINT64 = fieldType14;
            c = new FieldType[]{fieldType, fieldType2, fieldType3, fieldType4, fieldType5, fieldType6, fieldType7, fieldType8, u3Var, v3Var, w3Var, x3Var, fieldType9, fieldType10, fieldType11, fieldType12, fieldType13, fieldType14};
        }

        /* JADX WARN: Multi-variable type inference failed */
        public FieldType(String str, int i, JavaType javaType, int i2) {
            super(str, i);
            this.a = javaType;
            this.b = i2;
        }

        public static FieldType valueOf(String str) {
            return (FieldType) java.lang.Enum.valueOf(FieldType.class, str);
        }

        public static FieldType[] values() {
            return (FieldType[]) c.clone();
        }

        public JavaType getJavaType() {
            return this.a;
        }

        public int getWireType() {
            return this.b;
        }

        public boolean isPackable() {
            return true;
        }
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class JavaType {
        public static final JavaType BOOLEAN;
        public static final JavaType BYTE_STRING;
        public static final JavaType DOUBLE;
        public static final JavaType ENUM;
        public static final JavaType FLOAT;
        public static final JavaType INT;
        public static final JavaType LONG;
        public static final JavaType MESSAGE;
        public static final JavaType STRING;
        public static final /* synthetic */ JavaType[] a;

        static {
            JavaType javaType = new JavaType("INT", 0);
            INT = javaType;
            JavaType javaType2 = new JavaType("LONG", 1);
            LONG = javaType2;
            JavaType javaType3 = new JavaType("FLOAT", 2);
            FLOAT = javaType3;
            JavaType javaType4 = new JavaType("DOUBLE", 3);
            DOUBLE = javaType4;
            JavaType javaType5 = new JavaType("BOOLEAN", 4);
            BOOLEAN = javaType5;
            JavaType javaType6 = new JavaType("STRING", 5);
            STRING = javaType6;
            ByteString byteString = ByteString.EMPTY;
            JavaType javaType7 = new JavaType("BYTE_STRING", 6);
            BYTE_STRING = javaType7;
            JavaType javaType8 = new JavaType("ENUM", 7);
            ENUM = javaType8;
            JavaType javaType9 = new JavaType("MESSAGE", 8);
            MESSAGE = javaType9;
            a = new JavaType[]{javaType, javaType2, javaType3, javaType4, javaType5, javaType6, javaType7, javaType8, javaType9};
        }

        public static JavaType valueOf(String str) {
            return (JavaType) java.lang.Enum.valueOf(JavaType.class, str);
        }

        public static JavaType[] values() {
            return (JavaType[]) a.clone();
        }
    }

    private WireFormat() {
    }

    public static Object a(CodedInputStream codedInputStream, FieldType fieldType, jg2 jg2Var) {
        switch (t3.a[fieldType.ordinal()]) {
            case 1:
                return Double.valueOf(codedInputStream.readDouble());
            case 2:
                return Float.valueOf(codedInputStream.readFloat());
            case 3:
                return Long.valueOf(codedInputStream.readInt64());
            case 4:
                return Long.valueOf(codedInputStream.readUInt64());
            case 5:
                return Integer.valueOf(codedInputStream.readInt32());
            case 6:
                return Long.valueOf(codedInputStream.readFixed64());
            case 7:
                return Integer.valueOf(codedInputStream.readFixed32());
            case 8:
                return Boolean.valueOf(codedInputStream.readBool());
            case 9:
                return codedInputStream.readBytes();
            case 10:
                return Integer.valueOf(codedInputStream.readUInt32());
            case 11:
                return Integer.valueOf(codedInputStream.readSFixed32());
            case 12:
                return Long.valueOf(codedInputStream.readSFixed64());
            case 13:
                return Integer.valueOf(codedInputStream.readSInt32());
            case 14:
                return Long.valueOf(codedInputStream.readSInt64());
            case 15:
                return jg2Var.b(codedInputStream);
            case 16:
                jj1.h("readPrimitiveField() cannot handle nested groups.");
                return null;
            case 17:
                jj1.h("readPrimitiveField() cannot handle embedded messages.");
                return null;
            case 18:
                jj1.h("readPrimitiveField() cannot handle enums.");
                return null;
            default:
                t31.b("There is no way to get here, but the compiler thinks otherwise.");
                return null;
        }
    }

    public static int getTagFieldNumber(int i) {
        return i >>> 3;
    }

    public static int getTagWireType(int i) {
        return i & 7;
    }
}
