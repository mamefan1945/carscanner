package defpackage;

import com.google.crypto.tink.Mac;
import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.internal.PrefixMap;
import java.security.GeneralSecurityException;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yu0 implements Mac {
    public final xu0 a;
    public final PrefixMap b;
    public final MonitoringClient.Logger c;
    public final MonitoringClient.Logger d;

    public yu0(xu0 xu0Var, PrefixMap prefixMap, MonitoringClient.Logger logger, MonitoringClient.Logger logger2) {
        this.a = xu0Var;
        this.b = prefixMap;
        this.c = logger;
        this.d = logger2;
    }

    @Override // com.google.crypto.tink.Mac
    public final byte[] computeMac(byte[] bArr) throws GeneralSecurityException {
        MonitoringClient.Logger logger = this.c;
        try {
            byte[] bArrComputeMac = this.a.mac.computeMac(bArr);
            int length = bArr.length;
            logger.getClass();
            return bArrComputeMac;
        } catch (GeneralSecurityException e) {
            logger.getClass();
            throw e;
        }
    }

    @Override // com.google.crypto.tink.Mac
    public final void verifyMac(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        Iterator it = this.b.getAllWithMatchingPrefix(bArr).iterator();
        while (true) {
            boolean zHasNext = it.hasNext();
            MonitoringClient.Logger logger = this.d;
            if (!zHasNext) {
                logger.getClass();
                p5.j("invalid MAC");
                return;
            } else {
                try {
                    ((xu0) it.next()).mac.verifyMac(bArr, bArr2);
                    int length = bArr2.length;
                    logger.getClass();
                    return;
                } catch (GeneralSecurityException unused) {
                }
            }
        }
    }
}
