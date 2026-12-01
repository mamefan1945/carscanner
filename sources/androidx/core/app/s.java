package androidx.core.app;

import android.os.Bundle;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.b2;
import defpackage.nc1;
import defpackage.u71;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s extends u71 {
    public final float a;
    public final String b;
    public final int c;
    public final int d;

    public s(String str, float f, int i, int i2) {
        this.a = f;
        this.b = NotificationCompat.Builder.a(str);
        nc1.b(i >= 0 && i <= 6, "Invalid minFractionDigits: %s", Integer.valueOf(i));
        nc1.b(i2 >= 0 && i2 <= 6, "Invalid maxFractionDigits: %s", Integer.valueOf(i2));
        nc1.b(i <= i2, "Invalid minFractionDigits/maxFractionDigits: %s/%s", Integer.valueOf(i), Integer.valueOf(i2));
        this.c = i;
        this.d = i2;
    }

    @Override // defpackage.u71
    public final void a(Bundle bundle) {
        bundle.putFloat(AppMeasurementSdk.ConditionalUserProperty.VALUE, this.a);
        bundle.putString("unit", this.b);
        bundle.putInt("minDigits", this.c);
        bundle.putInt("maxDigits", this.d);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof s)) {
            return false;
        }
        s sVar = (s) obj;
        if (this == sVar) {
            return true;
        }
        return this.a == sVar.a && Objects.equals(this.b, sVar.b) && this.c == sVar.c && this.d == sVar.d;
    }

    public final int hashCode() {
        return Objects.hash(Float.valueOf(this.a), this.b, Integer.valueOf(this.c), Integer.valueOf(this.d));
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(s.class.getSimpleName());
        sb.append("{mValue=");
        sb.append(this.a);
        sb.append(", mUnit=");
        sb.append(this.b);
        sb.append(", mMinFractionDigits=");
        sb.append(this.c);
        sb.append(", mMaxFractionDigits=");
        return b2.r(sb, "}", this.d);
    }
}
