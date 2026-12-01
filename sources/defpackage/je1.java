package defpackage;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.internal.PrefixMap;
import java.security.GeneralSecurityException;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class je1 implements PublicKeyVerify {
    public final PrefixMap a;
    public final MonitoringClient.Logger b;

    public je1(PrefixMap prefixMap, MonitoringClient.Logger logger) {
        this.a = prefixMap;
        this.b = logger;
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public final void verify(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        Iterator it = this.a.getAllWithMatchingPrefix(bArr).iterator();
        while (true) {
            boolean zHasNext = it.hasNext();
            MonitoringClient.Logger logger = this.b;
            if (!zHasNext) {
                logger.getClass();
                p5.j("invalid signature");
                return;
            } else {
                try {
                    ((ie1) it.next()).publicKeyVerify.verify(bArr, bArr2);
                    int length = bArr2.length;
                    logger.getClass();
                    return;
                } catch (GeneralSecurityException unused) {
                }
            }
        }
    }
}
