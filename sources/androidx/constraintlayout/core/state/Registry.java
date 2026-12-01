package androidx.constraintlayout.core.state;

import defpackage.hu0;
import java.util.HashMap;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Registry {
    public static final Registry b = new Registry();
    public final HashMap a = new HashMap();

    public static Registry getInstance() {
        return b;
    }

    public String currentContent(String str) {
        RegistryCallback registryCallback = (RegistryCallback) this.a.get(str);
        if (registryCallback != null) {
            return registryCallback.d();
        }
        return null;
    }

    public String currentLayoutInformation(String str) {
        RegistryCallback registryCallback = (RegistryCallback) this.a.get(str);
        if (registryCallback != null) {
            return registryCallback.g();
        }
        return null;
    }

    public long getLastModified(String str) {
        RegistryCallback registryCallback = (RegistryCallback) this.a.get(str);
        return registryCallback != null ? registryCallback.h() : hu0.MAX_VALUE;
    }

    public Set<String> getLayoutList() {
        return this.a.keySet();
    }

    public void register(String str, RegistryCallback registryCallback) {
        this.a.put(str, registryCallback);
    }

    public void setDrawDebug(String str, int i) {
        RegistryCallback registryCallback = (RegistryCallback) this.a.get(str);
        if (registryCallback != null) {
            registryCallback.a();
        }
    }

    public void setLayoutInformationMode(String str, int i) {
        RegistryCallback registryCallback = (RegistryCallback) this.a.get(str);
        if (registryCallback != null) {
            registryCallback.c();
        }
    }

    public void unregister(String str, RegistryCallback registryCallback) {
        this.a.remove(str);
    }

    public void updateContent(String str, String str2) {
        RegistryCallback registryCallback = (RegistryCallback) this.a.get(str);
        if (registryCallback != null) {
            registryCallback.e();
        }
    }

    public void updateDimensions(String str, int i, int i2) {
        RegistryCallback registryCallback = (RegistryCallback) this.a.get(str);
        if (registryCallback != null) {
            registryCallback.b();
        }
    }

    public void updateProgress(String str, float f) {
        RegistryCallback registryCallback = (RegistryCallback) this.a.get(str);
        if (registryCallback != null) {
            registryCallback.f();
        }
    }
}
