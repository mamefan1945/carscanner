package defpackage;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.internal.MonitoringClient;
import com.google.crypto.tink.internal.PrefixMap;
import java.security.GeneralSecurityException;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b4 implements Aead {
    public final a4 a;
    public final PrefixMap b;
    public final MonitoringClient.Logger c;
    public final MonitoringClient.Logger d;

    public b4(a4 a4Var, PrefixMap prefixMap, MonitoringClient.Logger logger, MonitoringClient.Logger logger2) {
        this.a = a4Var;
        this.b = prefixMap;
        this.c = logger;
        this.d = logger2;
    }

    @Override // com.google.crypto.tink.Aead
    public final byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        Iterator it = this.b.getAllWithMatchingPrefix(bArr).iterator();
        while (true) {
            boolean zHasNext = it.hasNext();
            MonitoringClient.Logger logger = this.d;
            if (!zHasNext) {
                logger.getClass();
                p5.j("decryption failed");
                return null;
            }
            try {
                byte[] bArrDecrypt = ((a4) it.next()).aead.decrypt(bArr, bArr2);
                int length = bArr.length;
                logger.getClass();
                return bArrDecrypt;
            } catch (GeneralSecurityException unused) {
            }
        }
    }

    @Override // com.google.crypto.tink.Aead
    public final byte[] encrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        MonitoringClient.Logger logger = this.c;
        try {
            byte[] bArrEncrypt = this.a.aead.encrypt(bArr, bArr2);
            int length = bArr.length;
            logger.getClass();
            return bArrEncrypt;
        } catch (GeneralSecurityException e) {
            logger.getClass();
            throw e;
        }
    }
}
