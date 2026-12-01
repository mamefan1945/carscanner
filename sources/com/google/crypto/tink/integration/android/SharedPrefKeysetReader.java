package com.google.crypto.tink.integration.android;

import android.content.Context;
import android.content.SharedPreferences;
import android.preference.PreferenceManager;
import com.google.crypto.tink.KeysetReader;
import com.google.crypto.tink.proto.EncryptedKeyset;
import com.google.crypto.tink.proto.Keyset;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.subtle.Hex;
import defpackage.b2;
import defpackage.jj1;
import java.io.CharConversionException;
import java.io.FileNotFoundException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SharedPrefKeysetReader implements KeysetReader {
    public final SharedPreferences a;
    public final String b;

    public SharedPrefKeysetReader(Context context, String str, String str2) {
        if (str == null) {
            jj1.h("keysetName cannot be null");
            throw null;
        }
        this.b = str;
        Context applicationContext = context.getApplicationContext();
        if (str2 == null) {
            this.a = PreferenceManager.getDefaultSharedPreferences(applicationContext);
        } else {
            this.a = applicationContext.getSharedPreferences(str2, 0);
        }
    }

    public final byte[] a() throws CharConversionException {
        String str = this.b;
        try {
            String string = this.a.getString(str, null);
            if (string != null) {
                return Hex.decode(string);
            }
            throw new FileNotFoundException("can't read keyset; the pref value " + str + " does not exist");
        } catch (ClassCastException | IllegalArgumentException unused) {
            throw new CharConversionException(b2.q("can't read keyset; the pref value ", str, " is not a valid hex string"));
        }
    }

    @Override // com.google.crypto.tink.KeysetReader
    public Keyset read() {
        return Keyset.parseFrom(a(), ExtensionRegistryLite.getEmptyRegistry());
    }

    @Override // com.google.crypto.tink.KeysetReader
    public EncryptedKeyset readEncrypted() {
        return EncryptedKeyset.parseFrom(a(), ExtensionRegistryLite.getEmptyRegistry());
    }
}
