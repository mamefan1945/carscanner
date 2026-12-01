package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.HybridEncrypt;
import com.google.crypto.tink.hybrid.HpkeParameters;
import com.google.crypto.tink.hybrid.HpkePublicKey;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.g9;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class HpkeEncrypt implements HybridEncrypt {
    public static final byte[] f = new byte[0];
    public final byte[] a;
    public final HpkeKem b;
    public final HpkeKdf c;
    public final HpkeAead d;
    public final byte[] e;

    public HpkeEncrypt(Bytes bytes, HpkeKem hpkeKem, HpkeKdf hpkeKdf, HpkeAead hpkeAead, Bytes bytes2) {
        this.a = bytes.toByteArray();
        this.b = hpkeKem;
        this.c = hpkeKdf;
        this.d = hpkeAead;
        this.e = bytes2.toByteArray();
    }

    public static HybridEncrypt create(HpkePublicKey hpkePublicKey) {
        HpkeParameters parameters = hpkePublicKey.getParameters();
        return new HpkeEncrypt(hpkePublicKey.getPublicKeyBytes(), HpkePrimitiveFactory.createKem(parameters.a), HpkePrimitiveFactory.createKdf(parameters.b), HpkePrimitiveFactory.createAead(parameters.c), hpkePublicKey.getOutputPrefix());
    }

    @Override // com.google.crypto.tink.HybridEncrypt
    public byte[] encrypt(byte[] bArr, byte[] bArr2) {
        if (bArr2 == null) {
            bArr2 = new byte[0];
        }
        byte[] bArr3 = bArr2;
        HpkeKem hpkeKem = this.b;
        g9 g9VarC = hpkeKem.c(this.a);
        HpkeContext hpkeContextB = HpkeContext.b(HpkeUtil.BASE_MODE, (byte[]) g9VarC.c, (byte[]) g9VarC.b, hpkeKem, this.c, this.d, bArr3);
        byte[] encapsulatedKey = hpkeContextB.getEncapsulatedKey();
        byte[] bArr4 = this.e;
        byte[] bArrSeal = hpkeContextB.seal(bArr, bArr4.length + encapsulatedKey.length, f);
        System.arraycopy(bArr4, 0, bArrSeal, 0, bArr4.length);
        System.arraycopy(encapsulatedKey, 0, bArrSeal, bArr4.length, encapsulatedKey.length);
        return bArrSeal;
    }
}
