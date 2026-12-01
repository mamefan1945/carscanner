package defpackage;

import android.text.TextUtils;
import androidx.emoji2.text.TypefaceEmojiRasterizer;
import com.google.crypto.tink.hybrid.internal.HpkeKdf;
import com.google.crypto.tink.hybrid.internal.HpkeUtil;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.EngineWrapper;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l40 implements j40, HpkeKdf {
    public final String a;

    public /* synthetic */ l40(String str) {
        this.a = str;
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKdf
    public byte[] b() throws GeneralSecurityException {
        switch (this.a) {
            case "HmacSha256":
                return HpkeUtil.HKDF_SHA256_KDF_ID;
            case "HmacSha384":
                return HpkeUtil.HKDF_SHA384_KDF_ID;
            case "HmacSha512":
                return HpkeUtil.HKDF_SHA512_KDF_ID;
            default:
                p5.j("Could not determine HPKE KDF ID");
                return null;
        }
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKdf
    public byte[] c(String str, byte[] bArr, byte[] bArr2, byte[] bArr3, int i) {
        return f(bArr, i, Bytes.concat(HpkeUtil.intToByteArray(2, i), HpkeUtil.c, bArr3, str.getBytes(Util.UTF_8), bArr2));
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKdf
    public byte[] d(byte[] bArr, byte[] bArr2, String str, byte[] bArr3) {
        return g(Bytes.concat(HpkeUtil.c, bArr3, str.getBytes(Util.UTF_8), bArr2), bArr);
    }

    @Override // defpackage.j40
    public boolean e(CharSequence charSequence, int i, int i2, TypefaceEmojiRasterizer typefaceEmojiRasterizer) {
        if (!TextUtils.equals(charSequence.subSequence(i, i2), this.a)) {
            return true;
        }
        typefaceEmojiRasterizer.setExclusion(true);
        return false;
    }

    public byte[] f(byte[] bArr, int i, byte[] bArr2) throws GeneralSecurityException {
        EngineFactory<EngineWrapper.TMac, Mac> engineFactory = EngineFactory.MAC;
        String str = this.a;
        Mac engineFactory2 = engineFactory.getInstance(str);
        if (i > engineFactory2.getMacLength() * p11.ACTION_MASK) {
            p5.j("size too large");
            return null;
        }
        byte[] bArr3 = new byte[i];
        engineFactory2.init(new SecretKeySpec(bArr, str));
        byte[] bArrDoFinal = new byte[0];
        int i2 = 1;
        int length = 0;
        while (true) {
            engineFactory2.update(bArrDoFinal);
            engineFactory2.update(bArr2);
            engineFactory2.update((byte) i2);
            bArrDoFinal = engineFactory2.doFinal();
            if (bArrDoFinal.length + length >= i) {
                System.arraycopy(bArrDoFinal, 0, bArr3, length, i - length);
                return bArr3;
            }
            System.arraycopy(bArrDoFinal, 0, bArr3, length, bArrDoFinal.length);
            length += bArrDoFinal.length;
            i2++;
        }
    }

    public byte[] g(byte[] bArr, byte[] bArr2) throws InvalidKeyException {
        EngineFactory<EngineWrapper.TMac, Mac> engineFactory = EngineFactory.MAC;
        String str = this.a;
        Mac engineFactory2 = engineFactory.getInstance(str);
        if (bArr2 == null || bArr2.length == 0) {
            engineFactory2.init(new SecretKeySpec(new byte[engineFactory2.getMacLength()], str));
        } else {
            engineFactory2.init(new SecretKeySpec(bArr2, str));
        }
        return engineFactory2.doFinal(bArr);
    }

    @Override // defpackage.j40
    public Object a() {
        return this;
    }
}
