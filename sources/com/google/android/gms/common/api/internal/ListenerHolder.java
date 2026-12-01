package com.google.android.gms.common.api.internal;

import android.os.Looper;
import defpackage.e03;
import defpackage.oh0;
import defpackage.w23;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ListenerHolder<L> {
    public final Executor a;
    public volatile ListenerKey b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ListenerKey<L> {
        public final Object a;
        public final String b;

        public ListenerKey(Object obj, String str) {
            this.a = obj;
            this.b = str;
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof ListenerKey)) {
                return false;
            }
            ListenerKey listenerKey = (ListenerKey) obj;
            return this.a == listenerKey.a && this.b.equals(listenerKey.b);
        }

        public final int hashCode() {
            return this.b.hashCode() + (System.identityHashCode(this.a) * 31);
        }

        public String toIdString() {
            int iIdentityHashCode = System.identityHashCode(this.a);
            String str = this.b;
            StringBuilder sb = new StringBuilder(String.valueOf(str).length() + 1 + String.valueOf(iIdentityHashCode).length());
            sb.append(str);
            sb.append("@");
            sb.append(iIdentityHashCode);
            return sb.toString();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Notifier<L> {
        void notifyListener(L l);

        void onNotifyListenerFailed();
    }

    public ListenerHolder(Looper looper, Object obj, String str) {
        this.a = new oh0(looper);
        e03.h(obj, "Listener must not be null");
        e03.f(str);
        this.b = new ListenerKey(obj, str);
    }

    public void clear() {
        this.b = null;
    }

    public ListenerKey<L> getListenerKey() {
        return this.b;
    }

    public boolean hasListener() {
        return this.b != null;
    }

    public void notifyListener(Notifier<? super L> notifier) {
        e03.h(notifier, "Notifier must not be null");
        this.a.execute(new w23((Object) this, (Object) notifier, (byte) 17));
    }

    public ListenerHolder(Object obj, String str, Executor executor) {
        e03.h(executor, "Executor must not be null");
        this.a = executor;
        e03.h(obj, "Listener must not be null");
        e03.f(str);
        this.b = new ListenerKey(obj, str);
    }
}
