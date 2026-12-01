package com.google.crypto.tink.internal;

import android.os.Build;
import com.bumptech.glide.load.Key;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBytes;
import defpackage.p5;
import defpackage.r72;
import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.Charset;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Util {
    public static final Charset UTF_8 = Charset.forName(Key.STRING_CHARSET_NAME);

    private Util() {
    }

    public static final Bytes checkedToBytesFromPrintableAscii(String str) throws GeneralSecurityException {
        byte[] bArr = new byte[str.length()];
        for (int i = 0; i < str.length(); i++) {
            char cCharAt = str.charAt(i);
            if (cCharAt < '!' || cCharAt > '~') {
                throw new GeneralSecurityException("Not a printable ASCII character: " + cCharAt);
            }
            bArr[i] = (byte) cCharAt;
        }
        return Bytes.copyFrom(bArr);
    }

    @Nullable
    public static Integer getAndroidApiLevel() {
        if (isAndroid()) {
            return Integer.valueOf(Build.VERSION.SDK_INT);
        }
        return null;
    }

    public static boolean isAndroid() {
        return Objects.equals(System.getProperty("java.vendor"), "The Android Project");
    }

    public static boolean isPrefix(byte[] bArr, byte[] bArr2) {
        if (bArr2.length < bArr.length) {
            return false;
        }
        for (int i = 0; i < bArr.length; i++) {
            if (bArr2[i] != bArr[i]) {
                return false;
            }
        }
        return true;
    }

    public static int randKeyId() {
        int i = 0;
        while (i == 0) {
            byte[] bArrRandBytes = Random.randBytes(4);
            i = (bArrRandBytes[3] & r72.MAX_VALUE) | ((bArrRandBytes[0] & r72.MAX_VALUE) << 24) | ((bArrRandBytes[1] & r72.MAX_VALUE) << 16) | ((bArrRandBytes[2] & r72.MAX_VALUE) << 8);
        }
        return i;
    }

    public static SecretBytes readIntoSecretBytes(InputStream inputStream, int i, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        byte[] bArr = new byte[i];
        int i2 = 0;
        while (i2 < i) {
            try {
                int i3 = inputStream.read(bArr, i2, i - i2);
                if (i3 == -1) {
                    throw new GeneralSecurityException("Not enough pseudorandomness provided");
                }
                i2 += i3;
            } catch (IOException unused) {
                p5.j("Reading pseudorandomness failed");
                return null;
            }
        }
        return SecretBytes.copyFrom(bArr, secretKeyAccess);
    }

    public static final Bytes toBytesFromPrintableAscii(String str) {
        byte[] bArr = new byte[str.length()];
        for (int i = 0; i < str.length(); i++) {
            char cCharAt = str.charAt(i);
            if (cCharAt < '!' || cCharAt > '~') {
                throw new TinkBugException("Not a printable ASCII character: " + cCharAt);
            }
            bArr[i] = (byte) cCharAt;
        }
        return Bytes.copyFrom(bArr);
    }
}
