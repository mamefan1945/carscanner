package defpackage;

import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.EngineWrapper;
import java.security.GeneralSecurityException;
import java.security.Provider;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u50 {
    public final /* synthetic */ byte a;
    public final EngineWrapper b;

    public /* synthetic */ u50(EngineWrapper engineWrapper, byte b) {
        this.a = b;
        this.b = engineWrapper;
    }

    public final Object a(String str) throws GeneralSecurityException {
        byte b = this.a;
        EngineWrapper engineWrapper = this.b;
        Object engineWrapper2 = null;
        switch (b) {
            case 0:
                Iterator<Provider> it = EngineFactory.toProviderList("GmsCore_OpenSSL", "AndroidOpenSSL").iterator();
                Exception exc = null;
                while (it.hasNext()) {
                    try {
                        return engineWrapper.getInstance(str, it.next());
                    } catch (Exception e) {
                        if (exc == null) {
                            exc = e;
                        }
                    }
                }
                return engineWrapper.getInstance(str, null);
            case 1:
                return engineWrapper.getInstance(str, null);
            default:
                Iterator<Provider> it2 = EngineFactory.toProviderList("GmsCore_OpenSSL", "AndroidOpenSSL", "Conscrypt").iterator();
                Exception exc2 = null;
                while (it2.hasNext()) {
                    try {
                        engineWrapper2 = engineWrapper.getInstance(str, it2.next());
                        return engineWrapper2;
                    } catch (Exception e2) {
                        if (exc2 == null) {
                            exc2 = e2;
                        }
                    }
                }
                kq0.m("No good Provider found.", exc2);
                return engineWrapper2;
        }
    }
}
