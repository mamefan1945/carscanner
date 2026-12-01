package com.google.crypto.tink.mac.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.mac.AesCmacKey;
import com.google.crypto.tink.mac.ChunkedMac;
import com.google.crypto.tink.mac.ChunkedMacComputation;
import com.google.crypto.tink.mac.ChunkedMacVerification;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import defpackage.pm;
import defpackage.rc;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class ChunkedAesCmacImpl implements ChunkedMac {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility b = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public final AesCmacKey a;

    public ChunkedAesCmacImpl(AesCmacKey aesCmacKey) throws GeneralSecurityException {
        if (b.isCompatible()) {
            this.a = aesCmacKey;
        } else {
            p5.j("Can not use AES-CMAC in FIPS-mode.");
            throw null;
        }
    }

    public ChunkedMacComputation createComputation() throws InvalidKeyException {
        pm pmVar = new pm();
        Cipher engineFactory = EngineFactory.CIPHER.getInstance("AES/ECB/NoPadding");
        engineFactory.init(1, new SecretKeySpec(this.a.getAesKey().toByteArray(InsecureSecretKeyAccess.get()), "AES"));
        AesUtil.dbl(AesUtil.dbl(engineFactory.doFinal(new byte[16])));
        ByteBuffer.allocate(16);
        return pmVar;
    }

    public ChunkedMacVerification createVerification(byte[] bArr) throws GeneralSecurityException {
        int length = bArr.length;
        AesCmacKey aesCmacKey = this.a;
        if (length < aesCmacKey.getOutputPrefix().size()) {
            p5.j("Tag too short");
            return null;
        }
        if (!aesCmacKey.getOutputPrefix().equals(Bytes.copyFrom(bArr, 0, aesCmacKey.getOutputPrefix().size()))) {
            p5.j("Wrong tag prefix");
            return null;
        }
        rc rcVar = new rc((byte) 3);
        Cipher engineFactory = EngineFactory.CIPHER.getInstance("AES/ECB/NoPadding");
        engineFactory.init(1, new SecretKeySpec(aesCmacKey.getAesKey().toByteArray(InsecureSecretKeyAccess.get()), "AES"));
        AesUtil.dbl(AesUtil.dbl(engineFactory.doFinal(new byte[16])));
        ByteBuffer.allocate(16);
        Bytes.copyFrom(bArr);
        return rcVar;
    }
}
