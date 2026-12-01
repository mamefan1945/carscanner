package defpackage;

import com.google.crypto.tink.hybrid.internal.HpkeKem;
import com.google.crypto.tink.hybrid.internal.HpkeKemPrivateKey;
import com.google.crypto.tink.hybrid.internal.HpkeUtil;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EllipticCurves;
import java.nio.charset.Charset;
import java.security.GeneralSecurityException;
import java.security.KeyPair;
import java.security.interfaces.ECPrivateKey;
import java.security.interfaces.ECPublicKey;
import javax.crypto.Mac;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v61 implements HpkeKem {
    public final EllipticCurves.CurveType a;
    public final l40 b;

    public v61(l40 l40Var, EllipticCurves.CurveType curveType) {
        this.b = l40Var;
        this.a = curveType;
    }

    public static v61 f(EllipticCurves.CurveType curveType) throws GeneralSecurityException {
        int i = u61.a[curveType.ordinal()];
        if (i == 1) {
            return new v61(new l40("HmacSha256"), EllipticCurves.CurveType.NIST_P256);
        }
        if (i == 2) {
            return new v61(new l40("HmacSha384"), EllipticCurves.CurveType.NIST_P384);
        }
        if (i == 3) {
            return new v61(new l40("HmacSha512"), EllipticCurves.CurveType.NIST_P521);
        }
        my1.i(curveType, "invalid curve type: ");
        return null;
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final g9 a(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey) throws GeneralSecurityException {
        EllipticCurves.CurveType curveType = this.a;
        KeyPair keyPairGenerateKeyPair = EllipticCurves.generateKeyPair(curveType);
        EllipticCurves.PointFormatType pointFormatType = EllipticCurves.PointFormatType.UNCOMPRESSED;
        ECPublicKey ecPublicKey = EllipticCurves.getEcPublicKey(curveType, pointFormatType, bArr);
        byte[] bArrConcat = Bytes.concat(EllipticCurves.computeSharedSecret((ECPrivateKey) keyPairGenerateKeyPair.getPrivate(), ecPublicKey), EllipticCurves.computeSharedSecret(EllipticCurves.getEcPrivateKey(curveType, hpkeKemPrivateKey.a.toByteArray()), ecPublicKey));
        byte[] bArrPointEncode = EllipticCurves.pointEncode(curveType, pointFormatType, ((ECPublicKey) keyPairGenerateKeyPair.getPublic()).getW());
        byte[] bArrConcat2 = Bytes.concat(bArrPointEncode, bArr, hpkeKemPrivateKey.b.toByteArray());
        byte[] bArrConcat3 = Bytes.concat(HpkeUtil.a, e());
        l40 l40Var = this.b;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr2 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return new g9(l40Var.f(l40Var.g(Bytes.concat(bArr2, bArrConcat3, "eae_prk".getBytes(charset), bArrConcat), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr2, bArrConcat3, "shared_secret".getBytes(charset), bArrConcat2)), bArrPointEncode, (byte) 12);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final byte[] b(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey, byte[] bArr2) throws GeneralSecurityException {
        byte[] byteArray = hpkeKemPrivateKey.a.toByteArray();
        EllipticCurves.CurveType curveType = this.a;
        ECPrivateKey ecPrivateKey = EllipticCurves.getEcPrivateKey(curveType, byteArray);
        EllipticCurves.PointFormatType pointFormatType = EllipticCurves.PointFormatType.UNCOMPRESSED;
        byte[] bArrConcat = Bytes.concat(EllipticCurves.computeSharedSecret(ecPrivateKey, EllipticCurves.getEcPublicKey(curveType, pointFormatType, bArr)), EllipticCurves.computeSharedSecret(ecPrivateKey, EllipticCurves.getEcPublicKey(curveType, pointFormatType, bArr2)));
        byte[] bArrConcat2 = Bytes.concat(bArr, hpkeKemPrivateKey.b.toByteArray(), bArr2);
        byte[] bArrConcat3 = Bytes.concat(HpkeUtil.a, e());
        l40 l40Var = this.b;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr3 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return l40Var.f(l40Var.g(Bytes.concat(bArr3, bArrConcat3, "eae_prk".getBytes(charset), bArrConcat), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr3, bArrConcat3, "shared_secret".getBytes(charset), bArrConcat2));
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final g9 c(byte[] bArr) throws GeneralSecurityException {
        EllipticCurves.CurveType curveType = this.a;
        KeyPair keyPairGenerateKeyPair = EllipticCurves.generateKeyPair(curveType);
        EllipticCurves.PointFormatType pointFormatType = EllipticCurves.PointFormatType.UNCOMPRESSED;
        byte[] bArrComputeSharedSecret = EllipticCurves.computeSharedSecret((ECPrivateKey) keyPairGenerateKeyPair.getPrivate(), EllipticCurves.getEcPublicKey(curveType, pointFormatType, bArr));
        byte[] bArrPointEncode = EllipticCurves.pointEncode(curveType, pointFormatType, ((ECPublicKey) keyPairGenerateKeyPair.getPublic()).getW());
        byte[] bArrConcat = Bytes.concat(bArrPointEncode, bArr);
        byte[] bArrConcat2 = Bytes.concat(HpkeUtil.a, e());
        l40 l40Var = this.b;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr2 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return new g9(l40Var.f(l40Var.g(Bytes.concat(bArr2, bArrConcat2, "eae_prk".getBytes(charset), bArrComputeSharedSecret), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr2, bArrConcat2, "shared_secret".getBytes(charset), bArrConcat)), bArrPointEncode, (byte) 12);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final byte[] d(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey) throws GeneralSecurityException {
        byte[] byteArray = hpkeKemPrivateKey.a.toByteArray();
        EllipticCurves.CurveType curveType = this.a;
        byte[] bArrComputeSharedSecret = EllipticCurves.computeSharedSecret(EllipticCurves.getEcPrivateKey(curveType, byteArray), EllipticCurves.getEcPublicKey(curveType, EllipticCurves.PointFormatType.UNCOMPRESSED, bArr));
        byte[] bArrConcat = Bytes.concat(bArr, hpkeKemPrivateKey.b.toByteArray());
        byte[] bArrConcat2 = Bytes.concat(HpkeUtil.a, e());
        l40 l40Var = this.b;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr2 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return l40Var.f(l40Var.g(Bytes.concat(bArr2, bArrConcat2, "eae_prk".getBytes(charset), bArrComputeSharedSecret), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr2, bArrConcat2, "shared_secret".getBytes(charset), bArrConcat));
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final byte[] e() throws GeneralSecurityException {
        int i = u61.a[this.a.ordinal()];
        if (i == 1) {
            return HpkeUtil.P256_HKDF_SHA256_KEM_ID;
        }
        if (i == 2) {
            return HpkeUtil.P384_HKDF_SHA384_KEM_ID;
        }
        if (i == 3) {
            return HpkeUtil.P521_HKDF_SHA512_KEM_ID;
        }
        p5.j("Could not determine HPKE KEM ID");
        return null;
    }
}
