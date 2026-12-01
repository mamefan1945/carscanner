package com.google.crypto.tink.mac.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.mac.ChunkedMac;
import com.google.crypto.tink.mac.ChunkedMacComputation;
import com.google.crypto.tink.mac.ChunkedMacVerification;
import com.google.crypto.tink.mac.HmacKey;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.EngineWrapper;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import defpackage.qc;
import defpackage.qm;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class ChunkedHmacImpl implements ChunkedMac {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility b = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public final HmacKey a;

    public ChunkedHmacImpl(HmacKey hmacKey) throws GeneralSecurityException {
        if (b.isCompatible()) {
            this.a = hmacKey;
        } else {
            p5.j("Can not use HMAC in FIPS-mode, as BoringCrypto module is not available.");
            throw null;
        }
    }

    public ChunkedMacComputation createComputation() throws InvalidKeyException {
        qm qmVar = new qm();
        EngineFactory<EngineWrapper.TMac, Mac> engineFactory = EngineFactory.MAC;
        StringBuilder sb = new StringBuilder("HMAC");
        HmacKey hmacKey = this.a;
        sb.append(hmacKey.getParameters().getHashType());
        engineFactory.getInstance(sb.toString()).init(new SecretKeySpec(hmacKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), "HMAC"));
        return qmVar;
    }

    public ChunkedMacVerification createVerification(byte[] bArr) throws GeneralSecurityException {
        int length = bArr.length;
        HmacKey hmacKey = this.a;
        if (length < hmacKey.getOutputPrefix().size()) {
            p5.j("Tag too short");
            return null;
        }
        if (!hmacKey.getOutputPrefix().equals(Bytes.copyFrom(bArr, 0, hmacKey.getOutputPrefix().size()))) {
            p5.j("Wrong tag prefix");
            return null;
        }
        qc qcVar = new qc((byte) 4);
        EngineFactory.MAC.getInstance("HMAC" + hmacKey.getParameters().getHashType()).init(new SecretKeySpec(hmacKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), "HMAC"));
        Bytes.copyFrom(bArr);
        return qcVar;
    }
}
