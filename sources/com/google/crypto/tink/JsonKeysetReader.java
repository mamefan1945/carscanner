package com.google.crypto.tink;

import androidx.core.app.NotificationCompat;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import com.google.crypto.tink.internal.JsonParser;
import com.google.crypto.tink.proto.EncryptedKeyset;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyStatusType;
import com.google.crypto.tink.proto.Keyset;
import com.google.crypto.tink.proto.KeysetInfo;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.subtle.Base64;
import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonObject;
import com.google.gson.JsonParseException;
import defpackage.aa2;
import defpackage.gi0;
import defpackage.hv1;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.Charset;
import java.nio.file.Path;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JsonKeysetReader implements KeysetReader {
    public static final Charset c = Charset.forName(com.bumptech.glide.load.Key.STRING_CHARSET_NAME);
    public final InputStream a;
    public boolean b = false;

    public JsonKeysetReader(InputStream inputStream) {
        this.a = inputStream;
    }

    public static int b(JsonElement jsonElement) throws IOException {
        if (!jsonElement.isJsonPrimitive()) {
            gi0.l("invalid key id: not a JSON primitive");
            return 0;
        }
        if (!jsonElement.getAsJsonPrimitive().isNumber()) {
            gi0.l("invalid key id: not a JSON number");
            return 0;
        }
        try {
            long parsedNumberAsLongOrThrow = JsonParser.getParsedNumberAsLongOrThrow(jsonElement.getAsJsonPrimitive().getAsNumber());
            if (parsedNumberAsLongOrThrow <= 4294967295L && parsedNumberAsLongOrThrow >= hv1.NodeMetaAndPreviousMask) {
                return (int) parsedNumberAsLongOrThrow;
            }
            gi0.l("invalid key id");
            return 0;
        } catch (NumberFormatException e) {
            throw new IOException(e);
        }
    }

    @Deprecated
    public static JsonKeysetReader withBytes(byte[] bArr) {
        return new JsonKeysetReader(new ByteArrayInputStream(bArr));
    }

    @Deprecated
    public static JsonKeysetReader withFile(File file) {
        return withInputStream(new FileInputStream(file));
    }

    public static JsonKeysetReader withInputStream(InputStream inputStream) {
        return new JsonKeysetReader(inputStream);
    }

    @Deprecated
    public static JsonKeysetReader withJsonObject(Object obj) {
        return withString(obj.toString());
    }

    @Deprecated
    public static JsonKeysetReader withPath(String str) {
        return withInputStream(new FileInputStream(new File(str)));
    }

    public static JsonKeysetReader withString(String str) {
        return new JsonKeysetReader(new ByteArrayInputStream(str.getBytes(c)));
    }

    public final EncryptedKeyset a(JsonObject jsonObject) {
        KeyStatusType keyStatusType;
        OutputPrefixType outputPrefixType;
        if (!jsonObject.has("encryptedKeyset")) {
            throw new JsonParseException("invalid encrypted keyset");
        }
        byte[] bArrUrlSafeDecode = this.b ? Base64.urlSafeDecode(jsonObject.get("encryptedKeyset").getAsString()) : Base64.decode(jsonObject.get("encryptedKeyset").getAsString());
        if (!jsonObject.has("keysetInfo")) {
            return EncryptedKeyset.newBuilder().setEncryptedKeyset(ByteString.copyFrom(bArrUrlSafeDecode)).build();
        }
        EncryptedKeyset.Builder encryptedKeyset = EncryptedKeyset.newBuilder().setEncryptedKeyset(ByteString.copyFrom(bArrUrlSafeDecode));
        JsonObject asJsonObject = jsonObject.getAsJsonObject("keysetInfo");
        KeysetInfo.Builder builderNewBuilder = KeysetInfo.newBuilder();
        if (asJsonObject.has("primaryKeyId")) {
            builderNewBuilder.setPrimaryKeyId(b(asJsonObject.get("primaryKeyId")));
        }
        if (asJsonObject.has("keyInfo")) {
            JsonArray asJsonArray = asJsonObject.getAsJsonArray("keyInfo");
            for (int i = 0; i < asJsonArray.size(); i++) {
                JsonObject asJsonObject2 = asJsonArray.get(i).getAsJsonObject();
                KeysetInfo.KeyInfo.Builder builderNewBuilder2 = KeysetInfo.KeyInfo.newBuilder();
                String asString = asJsonObject2.get(NotificationCompat.CATEGORY_STATUS).getAsString();
                asString.getClass();
                switch (asString) {
                    case "ENABLED":
                        keyStatusType = KeyStatusType.ENABLED;
                        break;
                    case "DESTROYED":
                        keyStatusType = KeyStatusType.DESTROYED;
                        break;
                    case "DISABLED":
                        keyStatusType = KeyStatusType.DISABLED;
                        break;
                    default:
                        throw new JsonParseException("unknown status: ".concat(asString));
                }
                KeysetInfo.KeyInfo.Builder keyId = builderNewBuilder2.setStatus(keyStatusType).setKeyId(b(asJsonObject2.get("keyId")));
                String asString2 = asJsonObject2.get("outputPrefixType").getAsString();
                asString2.getClass();
                switch (asString2) {
                    case "LEGACY":
                        outputPrefixType = OutputPrefixType.LEGACY;
                        break;
                    case "RAW":
                        outputPrefixType = OutputPrefixType.RAW;
                        break;
                    case "TINK":
                        outputPrefixType = OutputPrefixType.TINK;
                        break;
                    case "CRUNCHY":
                        outputPrefixType = OutputPrefixType.CRUNCHY;
                        break;
                    default:
                        throw new JsonParseException("unknown output prefix type: ".concat(asString2));
                }
                builderNewBuilder.addKeyInfo(keyId.setOutputPrefixType(outputPrefixType).setTypeUrl(asJsonObject2.get("typeUrl").getAsString()).build());
            }
        }
        return encryptedKeyset.setKeysetInfo(builderNewBuilder.build()).build();
    }

    public final Keyset c(JsonObject jsonObject) {
        KeyStatusType keyStatusType;
        OutputPrefixType outputPrefixType;
        KeyData.KeyMaterialType keyMaterialType;
        if (!jsonObject.has("key")) {
            throw new JsonParseException("invalid keyset: no key");
        }
        JsonElement jsonElement = jsonObject.get("key");
        if (!jsonElement.isJsonArray()) {
            throw new JsonParseException("invalid keyset: key must be an array");
        }
        JsonArray asJsonArray = jsonElement.getAsJsonArray();
        if (asJsonArray.size() == 0) {
            throw new JsonParseException("invalid keyset: key is empty");
        }
        Keyset.Builder builderNewBuilder = Keyset.newBuilder();
        if (jsonObject.has("primaryKeyId")) {
            builderNewBuilder.setPrimaryKeyId(b(jsonObject.get("primaryKeyId")));
        }
        for (int i = 0; i < asJsonArray.size(); i++) {
            JsonObject asJsonObject = asJsonArray.get(i).getAsJsonObject();
            if (!asJsonObject.has("keyData") || !asJsonObject.has(NotificationCompat.CATEGORY_STATUS) || !asJsonObject.has("keyId") || !asJsonObject.has("outputPrefixType")) {
                throw new JsonParseException("invalid key");
            }
            JsonElement jsonElement2 = asJsonObject.get("keyData");
            if (!jsonElement2.isJsonObject()) {
                throw new JsonParseException("invalid key: keyData must be an object");
            }
            Keyset.Key.Builder builderNewBuilder2 = Keyset.Key.newBuilder();
            String asString = asJsonObject.get(NotificationCompat.CATEGORY_STATUS).getAsString();
            asString.getClass();
            switch (asString) {
                case "ENABLED":
                    keyStatusType = KeyStatusType.ENABLED;
                    break;
                case "DESTROYED":
                    keyStatusType = KeyStatusType.DESTROYED;
                    break;
                case "DISABLED":
                    keyStatusType = KeyStatusType.DISABLED;
                    break;
                default:
                    throw new JsonParseException("unknown status: ".concat(asString));
            }
            Keyset.Key.Builder keyId = builderNewBuilder2.setStatus(keyStatusType).setKeyId(b(asJsonObject.get("keyId")));
            String asString2 = asJsonObject.get("outputPrefixType").getAsString();
            asString2.getClass();
            switch (asString2) {
                case "LEGACY":
                    outputPrefixType = OutputPrefixType.LEGACY;
                    break;
                case "RAW":
                    outputPrefixType = OutputPrefixType.RAW;
                    break;
                case "TINK":
                    outputPrefixType = OutputPrefixType.TINK;
                    break;
                case "CRUNCHY":
                    outputPrefixType = OutputPrefixType.CRUNCHY;
                    break;
                default:
                    throw new JsonParseException("unknown output prefix type: ".concat(asString2));
            }
            Keyset.Key.Builder outputPrefixType2 = keyId.setOutputPrefixType(outputPrefixType);
            JsonObject asJsonObject2 = jsonElement2.getAsJsonObject();
            if (!asJsonObject2.has("typeUrl") || !asJsonObject2.has(AppMeasurementSdk.ConditionalUserProperty.VALUE) || !asJsonObject2.has("keyMaterialType")) {
                throw new JsonParseException("invalid keyData");
            }
            KeyData.Builder value = KeyData.newBuilder().setTypeUrl(asJsonObject2.get("typeUrl").getAsString()).setValue(ByteString.copyFrom(this.b ? Base64.urlSafeDecode(asJsonObject2.get(AppMeasurementSdk.ConditionalUserProperty.VALUE).getAsString()) : Base64.decode(asJsonObject2.get(AppMeasurementSdk.ConditionalUserProperty.VALUE).getAsString())));
            String asString3 = asJsonObject2.get("keyMaterialType").getAsString();
            asString3.getClass();
            switch (asString3) {
                case "REMOTE":
                    keyMaterialType = KeyData.KeyMaterialType.REMOTE;
                    break;
                case "SYMMETRIC":
                    keyMaterialType = KeyData.KeyMaterialType.SYMMETRIC;
                    break;
                case "ASYMMETRIC_PRIVATE":
                    keyMaterialType = KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE;
                    break;
                case "ASYMMETRIC_PUBLIC":
                    keyMaterialType = KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC;
                    break;
                default:
                    throw new JsonParseException("unknown key material type: ".concat(asString3));
            }
            builderNewBuilder.addKey(outputPrefixType2.setKeyData(value.setKeyMaterialType(keyMaterialType).build()).build());
        }
        return builderNewBuilder.build();
    }

    @Override // com.google.crypto.tink.KeysetReader
    public Keyset read() throws IOException {
        InputStream inputStream = this.a;
        try {
            try {
                Charset charset = aa2.UTF_8;
                ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
                byte[] bArr = new byte[1024];
                while (true) {
                    int i = inputStream.read(bArr);
                    if (i == -1) {
                        return c(JsonParser.parse(new String(byteArrayOutputStream.toByteArray(), c)).getAsJsonObject());
                    }
                    byteArrayOutputStream.write(bArr, 0, i);
                }
            } catch (JsonParseException | IllegalStateException e) {
                throw new IOException(e);
            }
        } finally {
            if (inputStream != null) {
                inputStream.close();
            }
        }
    }

    @Override // com.google.crypto.tink.KeysetReader
    public EncryptedKeyset readEncrypted() throws IOException {
        InputStream inputStream = this.a;
        try {
            try {
                Charset charset = aa2.UTF_8;
                ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
                byte[] bArr = new byte[1024];
                while (true) {
                    int i = inputStream.read(bArr);
                    if (i == -1) {
                        return a(JsonParser.parse(new String(byteArrayOutputStream.toByteArray(), c)).getAsJsonObject());
                    }
                    byteArrayOutputStream.write(bArr, 0, i);
                }
            } catch (JsonParseException | IllegalStateException e) {
                throw new IOException(e);
            }
        } finally {
            if (inputStream != null) {
                inputStream.close();
            }
        }
    }

    public JsonKeysetReader withUrlSafeBase64() {
        this.b = true;
        return this;
    }

    @Deprecated
    public static JsonKeysetReader withPath(Path path) {
        return withInputStream(new FileInputStream(path.toFile()));
    }
}
