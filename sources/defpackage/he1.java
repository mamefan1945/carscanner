package defpackage;

import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.internal.MonitoringClient;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class he1 implements PublicKeySign {
    public final ge1 a;
    public final MonitoringClient.Logger b;

    public he1(ge1 ge1Var, MonitoringClient.Logger logger) {
        this.a = ge1Var;
        this.b = logger;
    }

    @Override // com.google.crypto.tink.PublicKeySign
    public final byte[] sign(byte[] bArr) throws GeneralSecurityException {
        MonitoringClient.Logger logger = this.b;
        try {
            byte[] bArrSign = this.a.publicKeySign.sign(bArr);
            int length = bArr.length;
            logger.getClass();
            return bArrSign;
        } catch (GeneralSecurityException e) {
            logger.getClass();
            throw e;
        }
    }
}
