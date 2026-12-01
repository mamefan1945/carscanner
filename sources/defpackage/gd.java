package defpackage;

import android.content.Context;
import com.google.android.datatransport.runtime.backends.CreationContext;
import com.google.android.datatransport.runtime.time.Clock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gd extends CreationContext {
    public final Context a;
    public final Clock b;
    public final Clock c;
    public final String d;

    public gd(Context context, Clock clock, Clock clock2, String str) {
        if (context == null) {
            cs.h("Null applicationContext");
            throw null;
        }
        this.a = context;
        if (clock == null) {
            cs.h("Null wallClock");
            throw null;
        }
        this.b = clock;
        if (clock2 == null) {
            cs.h("Null monotonicClock");
            throw null;
        }
        this.c = clock2;
        if (str != null) {
            this.d = str;
        } else {
            cs.h("Null backendName");
            throw null;
        }
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (obj instanceof CreationContext) {
            CreationContext creationContext = (CreationContext) obj;
            if (this.a.equals(creationContext.getApplicationContext()) && this.b.equals(creationContext.getWallClock()) && this.c.equals(creationContext.getMonotonicClock()) && this.d.equals(creationContext.getBackendName())) {
                return true;
            }
        }
        return false;
    }

    @Override // com.google.android.datatransport.runtime.backends.CreationContext
    public final Context getApplicationContext() {
        return this.a;
    }

    @Override // com.google.android.datatransport.runtime.backends.CreationContext
    public final String getBackendName() {
        return this.d;
    }

    @Override // com.google.android.datatransport.runtime.backends.CreationContext
    public final Clock getMonotonicClock() {
        return this.c;
    }

    @Override // com.google.android.datatransport.runtime.backends.CreationContext
    public final Clock getWallClock() {
        return this.b;
    }

    public final int hashCode() {
        return this.d.hashCode() ^ ((((((this.a.hashCode() ^ 1000003) * 1000003) ^ this.b.hashCode()) * 1000003) ^ this.c.hashCode()) * 1000003);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("CreationContext{applicationContext=");
        sb.append(this.a);
        sb.append(", wallClock=");
        sb.append(this.b);
        sb.append(", monotonicClock=");
        sb.append(this.c);
        sb.append(", backendName=");
        return b2.s(sb, this.d, "}");
    }
}
