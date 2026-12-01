package defpackage;

import com.google.crypto.tink.HybridEncrypt;
import com.google.crypto.tink.internal.MonitoringClient;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ij0 implements HybridEncrypt {
    public final hj0 a;
    public final MonitoringClient.Logger b;

    public ij0(hj0 hj0Var, MonitoringClient.Logger logger) {
        this.a = hj0Var;
        this.b = logger;
    }

    @Override // com.google.crypto.tink.HybridEncrypt
    public final byte[] encrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        HybridEncrypt hybridEncrypt = this.a.hybridEncrypt;
        MonitoringClient.Logger logger = this.b;
        if (hybridEncrypt == null) {
            logger.getClass();
            p5.j("keyset without primary key");
            return null;
        }
        try {
            byte[] bArrEncrypt = hybridEncrypt.encrypt(bArr, bArr2);
            int length = bArr.length;
            logger.getClass();
            return bArrEncrypt;
        } catch (GeneralSecurityException e) {
            logger.getClass();
            throw e;
        }
    }
}
