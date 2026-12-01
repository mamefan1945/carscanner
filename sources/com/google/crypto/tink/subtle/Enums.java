package com.google.crypto.tink.subtle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Enums {

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class HashType {
        public static final HashType SHA1;
        public static final HashType SHA224;
        public static final HashType SHA256;
        public static final HashType SHA384;
        public static final HashType SHA512;
        public static final /* synthetic */ HashType[] a;

        static {
            HashType hashType = new HashType("SHA1", 0);
            SHA1 = hashType;
            HashType hashType2 = new HashType("SHA224", 1);
            SHA224 = hashType2;
            HashType hashType3 = new HashType("SHA256", 2);
            SHA256 = hashType3;
            HashType hashType4 = new HashType("SHA384", 3);
            SHA384 = hashType4;
            HashType hashType5 = new HashType("SHA512", 4);
            SHA512 = hashType5;
            a = new HashType[]{hashType, hashType2, hashType3, hashType4, hashType5};
        }

        public static HashType valueOf(String str) {
            return (HashType) Enum.valueOf(HashType.class, str);
        }

        public static HashType[] values() {
            return (HashType[]) a.clone();
        }
    }

    private Enums() {
    }
}
