package com.google.crypto.tink.internal;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import java.security.GeneralSecurityException;
import java.util.concurrent.ConcurrentHashMap;
import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class KeyManagerRegistry {
    public static final Logger c = Logger.getLogger(KeyManagerRegistry.class.getName());
    public static final KeyManagerRegistry d = new KeyManagerRegistry();
    public ConcurrentHashMap a;
    public ConcurrentHashMap b;

    public KeyManagerRegistry(KeyManagerRegistry keyManagerRegistry) {
        this.a = new ConcurrentHashMap(keyManagerRegistry.a);
        this.b = new ConcurrentHashMap(keyManagerRegistry.b);
    }

    public static KeyManagerRegistry globalInstance() {
        return d;
    }

    public static void resetGlobalInstanceTestOnly() {
        ConcurrentHashMap concurrentHashMap = new ConcurrentHashMap();
        KeyManagerRegistry keyManagerRegistry = d;
        keyManagerRegistry.a = concurrentHashMap;
        keyManagerRegistry.b = new ConcurrentHashMap();
    }

    public final synchronized KeyManager a(String str) {
        if (!this.a.containsKey(str)) {
            throw new GeneralSecurityException("No key manager found for key type " + str + ", see https://developers.google.com/tink/faq/registration_errors");
        }
        return (KeyManager) this.a.get(str);
    }

    public final synchronized void b(KeyManager keyManager, boolean z) {
        try {
            String keyType = keyManager.getKeyType();
            if (z && this.b.containsKey(keyType) && !((Boolean) this.b.get(keyType)).booleanValue()) {
                throw new GeneralSecurityException("New keys are already disallowed for key type " + keyType);
            }
            KeyManager keyManager2 = (KeyManager) this.a.get(keyType);
            if (keyManager2 != null && !keyManager2.getClass().equals(keyManager.getClass())) {
                c.warning("Attempted overwrite of a registered key manager for key type " + keyType);
                throw new GeneralSecurityException("typeUrl (" + keyType + ") is already registered with " + keyManager2.getClass().getName() + ", cannot be re-registered with " + keyManager.getClass().getName());
            }
            this.a.putIfAbsent(keyType, keyManager);
            this.b.put(keyType, Boolean.valueOf(z));
        } catch (Throwable th) {
            throw th;
        }
    }

    public <P> KeyManager<P> getKeyManager(String str, Class<P> cls) throws GeneralSecurityException {
        KeyManager<P> keyManagerA = a(str);
        if (keyManagerA.getPrimitiveClass().equals(cls)) {
            return keyManagerA;
        }
        StringBuilder sb = new StringBuilder("Primitive type ");
        sb.append(cls.getName());
        sb.append(" not supported by key manager of type ");
        sb.append(keyManagerA.getClass());
        Class primitiveClass = keyManagerA.getPrimitiveClass();
        sb.append(", which only supports: ");
        sb.append(primitiveClass);
        throw new GeneralSecurityException(sb.toString());
    }

    public KeyManager<?> getUntypedKeyManager(String str) {
        return a(str);
    }

    public boolean isEmpty() {
        return this.a.isEmpty();
    }

    public boolean isNewKeyAllowed(String str) {
        return ((Boolean) this.b.get(str)).booleanValue();
    }

    public synchronized <P> void registerKeyManager(KeyManager<P> keyManager, boolean z) {
        registerKeyManagerWithFipsCompatibility(keyManager, TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS, z);
    }

    public synchronized <P> void registerKeyManagerWithFipsCompatibility(KeyManager<P> keyManager, TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility, boolean z) {
        if (!algorithmFipsCompatibility.isCompatible()) {
            throw new GeneralSecurityException("Cannot register key manager: FIPS compatibility insufficient");
        }
        b(keyManager, z);
    }

    public synchronized void restrictToFipsIfEmptyAndGlobalInstance() {
        if (this != globalInstance()) {
            throw new GeneralSecurityException("Only the global instance can be restricted to FIPS.");
        }
        if (TinkFipsUtil.useOnlyFips()) {
            return;
        }
        if (!isEmpty()) {
            throw new GeneralSecurityException("Could not enable FIPS mode as Registry is not empty.");
        }
        TinkFipsUtil.setFipsRestricted();
    }

    public boolean typeUrlExists(String str) {
        return this.a.containsKey(str);
    }

    public KeyManagerRegistry() {
        this.a = new ConcurrentHashMap();
        this.b = new ConcurrentHashMap();
    }
}
