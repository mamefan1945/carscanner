package androidx.core.app;

import android.os.Bundle;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.b2;
import defpackage.u71;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t extends u71 {
    public final int a;
    public final String b;

    public t(int i, String str) {
        this.a = i;
        this.b = NotificationCompat.Builder.a(str);
    }

    @Override // defpackage.u71
    public final void a(Bundle bundle) {
        bundle.putInt(AppMeasurementSdk.ConditionalUserProperty.VALUE, this.a);
        bundle.putString("unit", this.b);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof t)) {
            return false;
        }
        t tVar = (t) obj;
        if (this == tVar) {
            return true;
        }
        return this.a == tVar.a && Objects.equals(this.b, tVar.b);
    }

    public final int hashCode() {
        return Objects.hash(Integer.valueOf(this.a), this.b);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(t.class.getSimpleName());
        sb.append("{mValue=");
        sb.append(this.a);
        sb.append(", mUnit=");
        return b2.s(sb, this.b, "}");
    }
}
