package defpackage;

import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.PrfHmacJce;
import java.security.GeneralSecurityException;
import javax.crypto.Mac;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bd1 extends ThreadLocal {
    public final /* synthetic */ PrfHmacJce a;

    public bd1(PrfHmacJce prfHmacJce) {
        this.a = prfHmacJce;
    }

    @Override // java.lang.ThreadLocal
    public final Object initialValue() {
        PrfHmacJce prfHmacJce = this.a;
        try {
            Mac engineFactory = EngineFactory.MAC.getInstance(prfHmacJce.b);
            engineFactory.init(prfHmacJce.c);
            return engineFactory;
        } catch (GeneralSecurityException e) {
            throw new IllegalStateException(e);
        }
    }
}
