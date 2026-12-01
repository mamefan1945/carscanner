package com.google.crypto.tink.shaded.protobuf;

import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RuntimeVersion {
    public static final RuntimeDomain DOMAIN;
    public static final int MAJOR = 4;
    public static final int MINOR = 28;
    public static final RuntimeDomain OSS_DOMAIN;
    public static final int OSS_MAJOR = 4;
    public static final int OSS_MINOR = 28;
    public static final int OSS_PATCH = 2;
    public static final String OSS_SUFFIX = "";
    public static final int PATCH = 2;
    public static final String SUFFIX = "";
    public static final String a;
    public static final Logger b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ProtobufRuntimeVersionException extends RuntimeException {
        public ProtobufRuntimeVersionException(String str) {
            super(str);
        }
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class RuntimeDomain {
        public static final RuntimeDomain GOOGLE_INTERNAL;
        public static final RuntimeDomain PUBLIC;
        public static final /* synthetic */ RuntimeDomain[] a;

        static {
            RuntimeDomain runtimeDomain = new RuntimeDomain("GOOGLE_INTERNAL", 0);
            GOOGLE_INTERNAL = runtimeDomain;
            RuntimeDomain runtimeDomain2 = new RuntimeDomain("PUBLIC", 1);
            PUBLIC = runtimeDomain2;
            a = new RuntimeDomain[]{runtimeDomain, runtimeDomain2};
        }

        public static RuntimeDomain valueOf(String str) {
            return (RuntimeDomain) java.lang.Enum.valueOf(RuntimeDomain.class, str);
        }

        public static RuntimeDomain[] values() {
            return (RuntimeDomain[]) a.clone();
        }
    }

    static {
        RuntimeDomain runtimeDomain = RuntimeDomain.PUBLIC;
        OSS_DOMAIN = runtimeDomain;
        DOMAIN = runtimeDomain;
        a = String.format("%d.%d.%d%s", 4, 28, 2, "");
        b = Logger.getLogger(RuntimeVersion.class.getName());
    }

    private RuntimeVersion() {
    }

    public static void validateProtobufGencodeVersion(RuntimeDomain runtimeDomain, int i, int i2, int i3, String str, String str2) {
        String str3 = System.getenv("TEMORARILY_DISABLE_PROTOBUF_VERSION_CHECK");
        if (str3 == null || !str3.equals("true")) {
            String str4 = System.getenv("TEMORARILY_DISABLE_PROTOBUF_VERSION_CHECK");
            if (str4 == null || !str4.equals("true")) {
                String str5 = String.format("%d.%d.%d%s", Integer.valueOf(i), Integer.valueOf(i2), Integer.valueOf(i3), str);
                if (i < 0 || i2 < 0 || i3 < 0) {
                    throw new ProtobufRuntimeVersionException("Invalid gencode version: ".concat(str5));
                }
                RuntimeDomain runtimeDomain2 = DOMAIN;
                if (runtimeDomain != runtimeDomain2) {
                    throw new ProtobufRuntimeVersionException("Detected mismatched Protobuf Gencode/Runtime domains when loading " + str2 + ": gencode " + runtimeDomain + ", runtime " + runtimeDomain2 + ". Cross-domain usage of Protobuf is not supported.");
                }
                Logger logger = b;
                String str6 = a;
                if (i != 4) {
                    if (i != 3) {
                        StringBuilder sb = new StringBuilder("Detected mismatched Protobuf Gencode/Runtime major versions when loading ");
                        sb.append(str2);
                        sb.append(": gencode ");
                        sb.append(str5);
                        sb.append(", runtime ");
                        throw new ProtobufRuntimeVersionException(defpackage.b2.s(sb, str6, ". Same major version is required."));
                    }
                    logger.warning(" Protobuf gencode version " + str5 + " is exactly one major version older than the runtime version " + str6 + " at " + str2 + ". Please update the gencode to avoid compatibility violations in the next runtime release.");
                }
                if (28 < i2 || (i2 == 28 && 2 < i3)) {
                    StringBuilder sb2 = new StringBuilder("Detected incompatible Protobuf Gencode/Runtime versions when loading ");
                    sb2.append(str2);
                    sb2.append(": gencode ");
                    sb2.append(str5);
                    sb2.append(", runtime ");
                    throw new ProtobufRuntimeVersionException(defpackage.b2.s(sb2, str6, ". Runtime version cannot be older than the linked gencode version."));
                }
                if (28 > i2 || 2 > i3) {
                    logger.warning(" Protobuf gencode version " + str5 + " is older than the runtime version " + str6 + " at " + str2 + ". Please avoid checked-in Protobuf gencode that can be obsolete.");
                }
                if (str.equals("")) {
                    return;
                }
                StringBuilder sb3 = new StringBuilder("Detected mismatched Protobuf Gencode/Runtime version suffixes when loading ");
                sb3.append(str2);
                sb3.append(": gencode ");
                sb3.append(str5);
                sb3.append(", runtime ");
                throw new ProtobufRuntimeVersionException(defpackage.b2.s(sb3, str6, ". Version suffixes must be the same."));
            }
        }
    }
}
