package androidx.core.app;

import android.os.Bundle;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.b2;
import defpackage.u71;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u extends u71 {
    public final String a;
    public final String b;

    public u(String str, String str2) {
        Objects.requireNonNull(str);
        this.a = NotificationCompat.Builder.a(str);
        this.b = NotificationCompat.Builder.a(str2);
    }

    @Override // defpackage.u71
    public final void a(Bundle bundle) {
        bundle.putString(AppMeasurementSdk.ConditionalUserProperty.VALUE, this.a);
        bundle.putString("unit", this.b);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof u)) {
            return false;
        }
        u uVar = (u) obj;
        if (this == uVar) {
            return true;
        }
        return Objects.equals(this.a, uVar.a) && Objects.equals(this.b, uVar.b);
    }

    public final int hashCode() {
        return Objects.hash(this.a, this.b);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(u.class.getSimpleName());
        sb.append("{mValue=");
        sb.append(this.a);
        sb.append(", mUnit=");
        return b2.s(sb, this.b, "}");
    }
}
