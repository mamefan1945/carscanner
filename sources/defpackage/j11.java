package defpackage;

import android.os.Build;
import android.os.Parcel;
import android.os.Parcelable;
import android.text.format.DateUtils;
import java.util.Arrays;
import java.util.Calendar;
import java.util.Date;
import java.util.GregorianCalendar;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j11 implements Comparable, Parcelable {
    public static final Parcelable.Creator<j11> CREATOR = new tl3(9);
    public final Calendar a;
    public final int b;
    public final int c;
    public final int d;
    public final int e;
    public final long f;
    public String g;

    public j11(Calendar calendar) {
        calendar.set(5, 1);
        Calendar calendarD = u92.d(calendar);
        this.a = calendarD;
        this.b = calendarD.get(2);
        this.c = calendarD.get(1);
        this.d = calendarD.getMaximum(7);
        this.e = calendarD.getActualMaximum(5);
        this.f = calendarD.getTimeInMillis();
    }

    public static j11 e(int i, int i2) {
        Calendar calendarI = u92.i(null);
        calendarI.set(1, i);
        calendarI.set(2, i2);
        return new j11(calendarI);
    }

    public static j11 g(long j) {
        Calendar calendarI = u92.i(null);
        calendarI.setTimeInMillis(j);
        return new j11(calendarI);
    }

    @Override // java.lang.Comparable
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final int compareTo(j11 j11Var) {
        return this.a.compareTo(j11Var.a);
    }

    @Override // android.os.Parcelable
    public final int describeContents() {
        return 0;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof j11)) {
            return false;
        }
        j11 j11Var = (j11) obj;
        return this.b == j11Var.b && this.c == j11Var.c;
    }

    public final String h() {
        String dateTime = this.g;
        if (dateTime == null) {
            long timeInMillis = this.a.getTimeInMillis();
            dateTime = Build.VERSION.SDK_INT >= 24 ? u92.c("yMMMM", Locale.getDefault()).format(new Date(timeInMillis)) : DateUtils.formatDateTime(null, timeInMillis, 8228);
            this.g = dateTime;
        }
        return dateTime;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Integer.valueOf(this.b), Integer.valueOf(this.c)});
    }

    public final int i(j11 j11Var) {
        if (this.a instanceof GregorianCalendar) {
            return (j11Var.b - this.b) + ((j11Var.c - this.c) * 12);
        }
        jj1.h("Only Gregorian calendars are supported.");
        return 0;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        parcel.writeInt(this.c);
        parcel.writeInt(this.b);
    }
}
