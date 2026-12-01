package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.aead.AesGcmParameters;
import com.google.crypto.tink.daead.AesSivParameters;
import com.google.crypto.tink.hybrid.EciesParameters;
import defpackage.my1;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EciesDemHelper {
    public static final byte[] a = new byte[0];

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Dem {
        byte[] a(byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4);

        int b();

        byte[] c(byte[] bArr, int i, byte[] bArr2);
    }

    private EciesDemHelper() {
    }

    public static Dem getDem(EciesParameters eciesParameters) throws GeneralSecurityException {
        Parameters demParameters = eciesParameters.getDemParameters();
        if (demParameters instanceof AesGcmParameters) {
            return new b((AesGcmParameters) demParameters);
        }
        if (demParameters instanceof AesCtrHmacAeadParameters) {
            return new a((AesCtrHmacAeadParameters) demParameters);
        }
        if (demParameters instanceof AesSivParameters) {
            return new c((AesSivParameters) demParameters);
        }
        my1.i(demParameters, "Unsupported DEM parameters: ");
        return null;
    }
}
