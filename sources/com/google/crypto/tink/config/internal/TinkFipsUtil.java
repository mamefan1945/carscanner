package com.google.crypto.tink.config.internal;

import com.google.crypto.tink.internal.Random;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TinkFipsUtil {
    public static final Logger a = Logger.getLogger(TinkFipsUtil.class.getName());
    public static final AtomicBoolean b = new AtomicBoolean(false);

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class AlgorithmFipsCompatibility {
        public static final AlgorithmFipsCompatibility ALGORITHM_NOT_FIPS;
        public static final AlgorithmFipsCompatibility ALGORITHM_REQUIRES_BORINGCRYPTO;
        public static final /* synthetic */ AlgorithmFipsCompatibility[] a;

        static {
            a aVar = new a();
            ALGORITHM_NOT_FIPS = aVar;
            b bVar = new b();
            ALGORITHM_REQUIRES_BORINGCRYPTO = bVar;
            a = new AlgorithmFipsCompatibility[]{aVar, bVar};
        }

        public static AlgorithmFipsCompatibility valueOf(String str) {
            return (AlgorithmFipsCompatibility) Enum.valueOf(AlgorithmFipsCompatibility.class, str);
        }

        public static AlgorithmFipsCompatibility[] values() {
            return (AlgorithmFipsCompatibility[]) a.clone();
        }

        public abstract boolean isCompatible();
    }

    private TinkFipsUtil() {
    }

    public static Boolean a() {
        try {
            return (Boolean) Class.forName("org.conscrypt.Conscrypt").getMethod("isBoringSslFIPSBuild", null).invoke(null, null);
        } catch (Exception unused) {
            a.info("Conscrypt is not available or does not support checking for FIPS build.");
            return Boolean.FALSE;
        }
    }

    public static boolean fipsModuleAvailable() {
        return a().booleanValue();
    }

    public static void setFipsRestricted() throws GeneralSecurityException {
        if (!a().booleanValue()) {
            p5.j("Conscrypt is not available or does not support checking for FIPS build.");
        } else {
            Random.validateUsesConscrypt();
            b.set(true);
        }
    }

    public static void unsetFipsRestricted() {
        b.set(false);
    }

    public static boolean useOnlyFips() {
        return b.get();
    }
}
