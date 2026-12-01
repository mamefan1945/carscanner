package com.google.crypto.tink;

import androidx.core.app.NotificationCompat;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import com.google.crypto.tink.proto.EncryptedKeyset;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.Keyset;
import com.google.crypto.tink.proto.KeysetInfo;
import com.google.crypto.tink.subtle.Base64;
import com.google.gson.JsonArray;
import com.google.gson.JsonObject;
import com.google.gson.JsonParseException;
import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.OutputStream;
import java.nio.charset.Charset;
import java.nio.file.Path;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class JsonKeysetWriter implements KeysetWriter {
    public static final Charset b = Charset.forName(com.bumptech.glide.load.Key.STRING_CHARSET_NAME);
    public final OutputStream a;

    public JsonKeysetWriter(OutputStream outputStream) {
        this.a = outputStream;
    }

    public static JsonObject a(Keyset keyset) {
        JsonObject jsonObject = new JsonObject();
        jsonObject.addProperty("primaryKeyId", Long.valueOf(((long) keyset.getPrimaryKeyId()) & 4294967295L));
        JsonArray jsonArray = new JsonArray();
        for (Keyset.Key key : keyset.getKeyList()) {
            JsonObject jsonObject2 = new JsonObject();
            KeyData keyData = key.getKeyData();
            JsonObject jsonObject3 = new JsonObject();
            jsonObject3.addProperty("typeUrl", keyData.getTypeUrl());
            jsonObject3.addProperty(AppMeasurementSdk.ConditionalUserProperty.VALUE, Base64.encode(keyData.getValue().toByteArray()));
            jsonObject3.addProperty("keyMaterialType", keyData.getKeyMaterialType().name());
            jsonObject2.add("keyData", jsonObject3);
            jsonObject2.addProperty(NotificationCompat.CATEGORY_STATUS, key.getStatus().name());
            jsonObject2.addProperty("keyId", Long.valueOf(((long) key.getKeyId()) & 4294967295L));
            jsonObject2.addProperty("outputPrefixType", key.getOutputPrefixType().name());
            jsonArray.add(jsonObject2);
        }
        jsonObject.add("key", jsonArray);
        return jsonObject;
    }

    @Deprecated
    public static KeysetWriter withFile(File file) {
        return withOutputStream(new FileOutputStream(file));
    }

    public static KeysetWriter withOutputStream(OutputStream outputStream) {
        return new JsonKeysetWriter(outputStream);
    }

    @Deprecated
    public static KeysetWriter withPath(String str) {
        return withOutputStream(new FileOutputStream(new File(str)));
    }

    @Override // com.google.crypto.tink.KeysetWriter
    public void write(EncryptedKeyset encryptedKeyset) throws IOException {
        JsonObject jsonObject = new JsonObject();
        jsonObject.addProperty("encryptedKeyset", Base64.encode(encryptedKeyset.getEncryptedKeyset().toByteArray()));
        KeysetInfo keysetInfo = encryptedKeyset.getKeysetInfo();
        JsonObject jsonObject2 = new JsonObject();
        jsonObject2.addProperty("primaryKeyId", Long.valueOf(((long) keysetInfo.getPrimaryKeyId()) & 4294967295L));
        JsonArray jsonArray = new JsonArray();
        for (KeysetInfo.KeyInfo keyInfo : keysetInfo.getKeyInfoList()) {
            JsonObject jsonObject3 = new JsonObject();
            jsonObject3.addProperty("typeUrl", keyInfo.getTypeUrl());
            jsonObject3.addProperty(NotificationCompat.CATEGORY_STATUS, keyInfo.getStatus().name());
            jsonObject3.addProperty("keyId", Long.valueOf(((long) keyInfo.getKeyId()) & 4294967295L));
            jsonObject3.addProperty("outputPrefixType", keyInfo.getOutputPrefixType().name());
            jsonArray.add(jsonObject3);
        }
        jsonObject2.add("keyInfo", jsonArray);
        jsonObject.add("keysetInfo", jsonObject2);
        String string = jsonObject.toString();
        Charset charset = b;
        byte[] bytes = string.getBytes(charset);
        OutputStream outputStream = this.a;
        outputStream.write(bytes);
        outputStream.write(System.lineSeparator().getBytes(charset));
        outputStream.close();
    }

    @Deprecated
    public static KeysetWriter withPath(Path path) {
        return withOutputStream(new FileOutputStream(path.toFile()));
    }

    @Override // com.google.crypto.tink.KeysetWriter
    public void write(Keyset keyset) throws IOException {
        OutputStream outputStream = this.a;
        try {
            try {
                String string = a(keyset).toString();
                Charset charset = b;
                outputStream.write(string.getBytes(charset));
                outputStream.write(System.lineSeparator().getBytes(charset));
                outputStream.close();
            } catch (JsonParseException e) {
                throw new IOException(e);
            }
        } catch (Throwable th) {
            outputStream.close();
            throw th;
        }
    }
}
