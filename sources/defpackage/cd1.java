package defpackage;

import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.prf.Prf;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cd1 implements Prf {
    public final Prf a;
    public final MonitoringClient.Logger b;

    public cd1(Prf prf, int i, MonitoringClient.Logger logger) {
        this.a = prf;
        this.b = logger;
    }

    @Override // com.google.crypto.tink.prf.Prf
    public final byte[] compute(byte[] bArr, int i) throws GeneralSecurityException {
        MonitoringClient.Logger logger = this.b;
        try {
            byte[] bArrCompute = this.a.compute(bArr, i);
            int length = bArr.length;
            logger.getClass();
            return bArrCompute;
        } catch (GeneralSecurityException e) {
            logger.getClass();
            throw e;
        }
    }
}
