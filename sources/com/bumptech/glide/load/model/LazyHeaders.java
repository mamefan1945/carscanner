package com.bumptech.glide.load.model;

import android.text.TextUtils;
import defpackage.zq0;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LazyHeaders implements Headers {
    public final Map a;
    public volatile Map b;

    public LazyHeaders(Map map) {
        this.a = Collections.unmodifiableMap(map);
    }

    public final HashMap a() {
        HashMap map = new HashMap();
        for (Map.Entry entry : this.a.entrySet()) {
            List list = (List) entry.getValue();
            StringBuilder sb = new StringBuilder();
            int size = list.size();
            for (int i = 0; i < size; i++) {
                String strA = ((LazyHeaderFactory) list.get(i)).a();
                if (!TextUtils.isEmpty(strA)) {
                    sb.append(strA);
                    if (i != list.size() - 1) {
                        sb.append(',');
                    }
                }
            }
            String string = sb.toString();
            if (!TextUtils.isEmpty(string)) {
                map.put(entry.getKey(), string);
            }
        }
        return map;
    }

    public final boolean equals(Object obj) {
        if (obj instanceof LazyHeaders) {
            return this.a.equals(((LazyHeaders) obj).a);
        }
        return false;
    }

    @Override // com.bumptech.glide.load.model.Headers
    public Map<String, String> getHeaders() {
        if (this.b == null) {
            synchronized (this) {
                try {
                    if (this.b == null) {
                        this.b = Collections.unmodifiableMap(a());
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        return this.b;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return "LazyHeaders{headers=" + this.a + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public static final Map d;
        public boolean a = true;
        public Map b = d;
        public boolean c = true;

        static {
            String property = System.getProperty("http.agent");
            if (!TextUtils.isEmpty(property)) {
                int length = property.length();
                StringBuilder sb = new StringBuilder(property.length());
                for (int i = 0; i < length; i++) {
                    char cCharAt = property.charAt(i);
                    if ((cCharAt > 31 || cCharAt == '\t') && cCharAt < 127) {
                        sb.append(cCharAt);
                    } else {
                        sb.append('?');
                    }
                }
                property = sb.toString();
            }
            HashMap map = new HashMap(2);
            if (!TextUtils.isEmpty(property)) {
                map.put("User-Agent", Collections.singletonList(new zq0(property)));
            }
            d = Collections.unmodifiableMap(map);
        }

        public final void a() {
            if (this.a) {
                this.a = false;
                HashMap map = new HashMap(this.b.size());
                for (Map.Entry entry : this.b.entrySet()) {
                    map.put(entry.getKey(), new ArrayList((Collection) entry.getValue()));
                }
                this.b = map;
            }
        }

        public Builder addHeader(String str, LazyHeaderFactory lazyHeaderFactory) {
            if (this.c && "User-Agent".equalsIgnoreCase(str)) {
                return setHeader(str, lazyHeaderFactory);
            }
            a();
            List arrayList = (List) this.b.get(str);
            if (arrayList == null) {
                arrayList = new ArrayList();
                this.b.put(str, arrayList);
            }
            arrayList.add(lazyHeaderFactory);
            return this;
        }

        public LazyHeaders build() {
            this.a = true;
            return new LazyHeaders(this.b);
        }

        public Builder setHeader(String str, LazyHeaderFactory lazyHeaderFactory) {
            a();
            Map map = this.b;
            if (lazyHeaderFactory == null) {
                map.remove(str);
            } else {
                List arrayList = (List) map.get(str);
                if (arrayList == null) {
                    arrayList = new ArrayList();
                    this.b.put(str, arrayList);
                }
                arrayList.clear();
                arrayList.add(lazyHeaderFactory);
            }
            if (this.c && "User-Agent".equalsIgnoreCase(str)) {
                this.c = false;
            }
            return this;
        }

        public Builder addHeader(String str, String str2) {
            return addHeader(str, new zq0(str2));
        }

        public Builder setHeader(String str, String str2) {
            return setHeader(str, str2 == null ? null : new zq0(str2));
        }
    }
}
