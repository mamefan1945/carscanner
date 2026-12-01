package com.google.crypto.tink.internal;

import com.google.errorprone.annotations.Immutable;
import defpackage.my1;
import java.util.Collections;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class MonitoringAnnotations {
    public static final MonitoringAnnotations EMPTY = newBuilder().build();
    public final Map a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public HashMap a = new HashMap();

        public Builder add(String str, String str2) {
            HashMap map = this.a;
            if (map != null) {
                map.put(str, str2);
                return this;
            }
            my1.k("add cannot be called after build()");
            return null;
        }

        public Builder addAll(Map<String, String> map) {
            HashMap map2 = this.a;
            if (map2 != null) {
                map2.putAll(map);
                return this;
            }
            my1.k("addAll cannot be called after build()");
            return null;
        }

        public MonitoringAnnotations build() {
            if (this.a == null) {
                my1.k("cannot call build() twice");
                return null;
            }
            MonitoringAnnotations monitoringAnnotations = new MonitoringAnnotations(Collections.unmodifiableMap(this.a));
            this.a = null;
            return monitoringAnnotations;
        }
    }

    public MonitoringAnnotations(Map map) {
        this.a = map;
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    public final boolean equals(Object obj) {
        if (obj instanceof MonitoringAnnotations) {
            return this.a.equals(((MonitoringAnnotations) obj).a);
        }
        return false;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public boolean isEmpty() {
        return this.a.isEmpty();
    }

    public Map<String, String> toMap() {
        return this.a;
    }

    public final String toString() {
        return this.a.toString();
    }
}
