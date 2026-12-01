package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import java.io.InputStream;
import java.security.GeneralSecurityException;
import java.util.HashMap;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MutableKeyDerivationRegistry {
    public static final MutableKeyDerivationRegistry b = new MutableKeyDerivationRegistry();
    public final HashMap a = new HashMap();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface InsecureKeyCreator<ParametersT extends Parameters> {
        Key a(Parameters parameters, InputStream inputStream, Integer num, SecretKeyAccess secretKeyAccess);
    }

    public static MutableKeyDerivationRegistry globalInstance() {
        return b;
    }

    public synchronized <ParametersT extends Parameters> void add(InsecureKeyCreator<ParametersT> insecureKeyCreator, Class<ParametersT> cls) {
        try {
            InsecureKeyCreator insecureKeyCreator2 = (InsecureKeyCreator) this.a.get(cls);
            if (insecureKeyCreator2 != null && !insecureKeyCreator2.equals(insecureKeyCreator)) {
                throw new GeneralSecurityException("Different key creator for parameters class already inserted");
            }
            this.a.put(cls, insecureKeyCreator);
        } catch (Throwable th) {
            throw th;
        }
    }

    public Key createKeyFromRandomness(Parameters parameters, InputStream inputStream, @Nullable Integer num, SecretKeyAccess secretKeyAccess) {
        Key keyA;
        synchronized (this) {
            InsecureKeyCreator insecureKeyCreator = (InsecureKeyCreator) this.a.get(parameters.getClass());
            if (insecureKeyCreator == null) {
                throw new GeneralSecurityException("Cannot use key derivation to derive key for parameters " + parameters + ": no key creator for this class was registered.");
            }
            keyA = insecureKeyCreator.a(parameters, inputStream, num, secretKeyAccess);
        }
        return keyA;
    }
}
