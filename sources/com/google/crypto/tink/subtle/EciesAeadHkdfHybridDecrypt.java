package com.google.crypto.tink.subtle;

import com.google.crypto.tink.HybridDecrypt;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.hybrid.EciesPrivateKey;
import com.google.crypto.tink.hybrid.EciesPublicKey;
import com.google.crypto.tink.hybrid.internal.EciesDemHelper;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.Util;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.NoSuchAlgorithmException;
import java.security.interfaces.ECPrivateKey;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EciesAeadHkdfHybridDecrypt implements HybridDecrypt {
    public final ECPrivateKey a;
    public final EciesHkdfRecipientKem b;
    public final String c;
    public final byte[] d;
    public final EllipticCurves.PointFormatType e;
    public final EciesDemHelper.Dem f;
    public final byte[] g;

    public EciesAeadHkdfHybridDecrypt(ECPrivateKey eCPrivateKey, byte[] bArr, String str, EllipticCurves.PointFormatType pointFormatType, EciesDemHelper.Dem dem, byte[] bArr2) {
        this.a = eCPrivateKey;
        this.b = new EciesHkdfRecipientKem(eCPrivateKey);
        this.d = bArr;
        this.c = str;
        this.e = pointFormatType;
        this.f = dem;
        this.g = bArr2;
    }

    public static HybridDecrypt create(EciesPrivateKey eciesPrivateKey) throws NoSuchAlgorithmException {
        ECPrivateKey ecPrivateKey = EllipticCurves.getEcPrivateKey((EllipticCurves.CurveType) EciesAeadHkdfHybridEncrypt.g.toProtoEnum(eciesPrivateKey.a.getParameters().getCurveType()), BigIntegerEncoding.toBigEndianBytes(eciesPrivateKey.getNistPrivateKeyValue().getBigInteger(InsecureSecretKeyAccess.get())));
        byte[] byteArray = new byte[0];
        EciesPublicKey eciesPublicKey = eciesPrivateKey.a;
        if (eciesPublicKey.getParameters().getSalt() != null) {
            byteArray = eciesPublicKey.getParameters().getSalt().toByteArray();
        }
        return new EciesAeadHkdfHybridDecrypt(ecPrivateKey, byteArray, EciesAeadHkdfHybridEncrypt.a(eciesPublicKey.getParameters().getHashType()), (EllipticCurves.PointFormatType) EciesAeadHkdfHybridEncrypt.h.toProtoEnum(eciesPublicKey.getParameters().getNistCurvePointFormat()), EciesDemHelper.getDem(eciesPublicKey.getParameters()), eciesPrivateKey.getOutputPrefix().toByteArray());
    }

    @Override // com.google.crypto.tink.HybridDecrypt
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.g;
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Invalid ciphertext (output prefix mismatch)");
            return null;
        }
        int length = bArr3.length;
        int iEncodingSizeInBytes = EllipticCurves.encodingSizeInBytes(this.a.getParams().getCurve(), this.e) + length;
        if (bArr.length < iEncodingSizeInBytes) {
            p5.j("ciphertext too short");
            return null;
        }
        byte[] bArrCopyOfRange = Arrays.copyOfRange(bArr, length, iEncodingSizeInBytes);
        EciesDemHelper.Dem dem = this.f;
        return dem.c(this.b.generateKey(bArrCopyOfRange, this.c, this.d, bArr2, dem.b(), this.e), iEncodingSizeInBytes, bArr);
    }
}
