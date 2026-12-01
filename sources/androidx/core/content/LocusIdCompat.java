package androidx.core.content;

import android.content.LocusId;
import android.os.Build;
import android.text.TextUtils;
import defpackage.jj1;
import defpackage.nc1;
import defpackage.ua;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LocusIdCompat {
    public final String a;
    public final LocusId b;

    public LocusIdCompat(String str) {
        if (TextUtils.isEmpty(str)) {
            jj1.h("id cannot be empty");
            throw null;
        }
        this.a = str;
        if (Build.VERSION.SDK_INT >= 29) {
            this.b = ua.b(str);
        } else {
            this.b = null;
        }
    }

    public static LocusIdCompat toLocusIdCompat(LocusId locusId) {
        nc1.f(locusId, "locusId cannot be null");
        String strK = ua.k(locusId);
        if (!TextUtils.isEmpty(strK)) {
            return new LocusIdCompat(strK);
        }
        jj1.h("id cannot be empty");
        return null;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || LocusIdCompat.class != obj.getClass()) {
            return false;
        }
        String str = ((LocusIdCompat) obj).a;
        String str2 = this.a;
        if (str2 == null) {
            return str == null;
        }
        return str2.equals(str);
    }

    public String getId() {
        return this.a;
    }

    public final int hashCode() {
        String str = this.a;
        return 31 + (str == null ? 0 : str.hashCode());
    }

    public LocusId toLocusId() {
        return this.b;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("LocusIdCompat[");
        sb.append(this.a.length() + "_chars");
        sb.append("]");
        return sb.toString();
    }
}
