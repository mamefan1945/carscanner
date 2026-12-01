package com.google.crypto.tink.internal;

import com.google.crypto.tink.Parameters;
import java.security.GeneralSecurityException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MutableParametersRegistry {
    public static final MutableParametersRegistry b = new MutableParametersRegistry();
    public final HashMap a = new HashMap();

    public static MutableParametersRegistry globalInstance() {
        return b;
    }

    public synchronized Parameters get(String str) {
        if (!this.a.containsKey(str)) {
            throw new GeneralSecurityException("Name " + str + " does not exist");
        }
        return (Parameters) this.a.get(str);
    }

    public synchronized List<String> getNames() {
        ArrayList arrayList;
        arrayList = new ArrayList();
        arrayList.addAll(this.a.keySet());
        return Collections.unmodifiableList(arrayList);
    }

    public synchronized void put(String str, Parameters parameters) {
        try {
            boolean zContainsKey = this.a.containsKey(str);
            HashMap map = this.a;
            if (!zContainsKey) {
                map.put(str, parameters);
                return;
            }
            if (((Parameters) map.get(str)).equals(parameters)) {
                return;
            }
            throw new GeneralSecurityException("Parameters object with name " + str + " already exists (" + this.a.get(str) + "), cannot insert " + parameters);
        } catch (Throwable th) {
            throw th;
        }
    }

    public synchronized void putAll(Map<String, Parameters> map) {
        for (Map.Entry<String, Parameters> entry : map.entrySet()) {
            put(entry.getKey(), entry.getValue());
        }
    }
}
