package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import defpackage.e4;
import defpackage.v20;
import java.security.GeneralSecurityException;
import java.util.HashMap;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MutableKeyCreationRegistry {
    public static final MutableKeyCreationRegistry b;
    public final HashMap a = new HashMap();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface KeyCreator<ParametersT extends Parameters> {
        Key a(Parameters parameters, Integer num);
    }

    static {
        e4 e4Var = new e4((byte) 23);
        MutableKeyCreationRegistry mutableKeyCreationRegistry = new MutableKeyCreationRegistry();
        try {
            mutableKeyCreationRegistry.add(e4Var, LegacyProtoParameters.class);
            b = mutableKeyCreationRegistry;
        } catch (GeneralSecurityException e) {
            v20.j("unexpected error.", e);
        }
    }

    public static MutableKeyCreationRegistry globalInstance() {
        return b;
    }

    public synchronized <ParametersT extends Parameters> void add(KeyCreator<ParametersT> keyCreator, Class<ParametersT> cls) {
        try {
            KeyCreator keyCreator2 = (KeyCreator) this.a.get(cls);
            if (keyCreator2 != null && !keyCreator2.equals(keyCreator)) {
                throw new GeneralSecurityException("Different key creator for parameters class " + cls + " already inserted");
            }
            this.a.put(cls, keyCreator);
        } catch (Throwable th) {
            throw th;
        }
    }

    public Key createKey(Parameters parameters, @Nullable Integer num) {
        Key keyA;
        synchronized (this) {
            KeyCreator keyCreator = (KeyCreator) this.a.get(parameters.getClass());
            if (keyCreator == null) {
                throw new GeneralSecurityException("Cannot create a new key for parameters " + parameters + ": no key creator for this class was registered.");
            }
            keyA = keyCreator.a(parameters, num);
        }
        return keyA;
    }
}
