package com.google.crypto.tink.integration.android;

import android.content.Context;
import android.content.SharedPreferences;
import android.preference.PreferenceManager;
import com.google.crypto.tink.KeysetWriter;
import com.google.crypto.tink.proto.EncryptedKeyset;
import com.google.crypto.tink.proto.Keyset;
import com.google.crypto.tink.subtle.Hex;
import defpackage.gi0;
import defpackage.jj1;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SharedPrefKeysetWriter implements KeysetWriter {
    public final SharedPreferences.Editor a;
    public final String b;

    public SharedPrefKeysetWriter(Context context, String str, String str2) {
        if (str == null) {
            jj1.h("keysetName cannot be null");
            throw null;
        }
        this.b = str;
        Context applicationContext = context.getApplicationContext();
        if (str2 == null) {
            this.a = PreferenceManager.getDefaultSharedPreferences(applicationContext).edit();
        } else {
            this.a = applicationContext.getSharedPreferences(str2, 0).edit();
        }
    }

    @Override // com.google.crypto.tink.KeysetWriter
    public void write(Keyset keyset) throws IOException {
        if (this.a.putString(this.b, Hex.encode(keyset.toByteArray())).commit()) {
            return;
        }
        gi0.l("Failed to write to SharedPreferences");
    }

    @Override // com.google.crypto.tink.KeysetWriter
    public void write(EncryptedKeyset encryptedKeyset) throws IOException {
        if (this.a.putString(this.b, Hex.encode(encryptedKeyset.toByteArray())).commit()) {
            return;
        }
        gi0.l("Failed to write to SharedPreferences");
    }
}
