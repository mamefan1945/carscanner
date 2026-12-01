package com.google.android.material.datepicker;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import defpackage.j11;
import defpackage.jj1;
import defpackage.u92;
import java.util.Arrays;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CalendarConstraints implements Parcelable {
    public static final Parcelable.Creator<CalendarConstraints> CREATOR = new a();
    public final j11 a;
    public final j11 b;
    public final DateValidator c;
    public j11 d;
    public final int e;
    public final int f;
    public final int g;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface DateValidator extends Parcelable {
        boolean isValid(long j);
    }

    public CalendarConstraints(j11 j11Var, j11 j11Var2, DateValidator dateValidator, j11 j11Var3, int i) {
        Objects.requireNonNull(j11Var, "start cannot be null");
        Objects.requireNonNull(j11Var2, "end cannot be null");
        Objects.requireNonNull(dateValidator, "validator cannot be null");
        this.a = j11Var;
        this.b = j11Var2;
        this.d = j11Var3;
        this.e = i;
        this.c = dateValidator;
        if (j11Var3 != null && j11Var.a.compareTo(j11Var3.a) > 0) {
            jj1.h("start Month cannot be after current Month");
            throw null;
        }
        if (j11Var3 != null && j11Var3.a.compareTo(j11Var2.a) > 0) {
            jj1.h("current Month cannot be after end Month");
            throw null;
        }
        if (i < 0 || i > u92.i(null).getMaximum(7)) {
            jj1.h("firstDayOfWeek is not valid");
            throw null;
        }
        this.g = j11Var.i(j11Var2) + 1;
        this.f = (j11Var2.c - j11Var.c) + 1;
    }

    @Override // android.os.Parcelable
    public int describeContents() {
        return 0;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof CalendarConstraints)) {
            return false;
        }
        CalendarConstraints calendarConstraints = (CalendarConstraints) obj;
        return this.a.equals(calendarConstraints.a) && this.b.equals(calendarConstraints.b) && Objects.equals(this.d, calendarConstraints.d) && this.e == calendarConstraints.e && this.c.equals(calendarConstraints.c);
    }

    public DateValidator getDateValidator() {
        return this.c;
    }

    public long getEndMs() {
        return this.b.f;
    }

    public Long getOpenAtMs() {
        j11 j11Var = this.d;
        if (j11Var == null) {
            return null;
        }
        return Long.valueOf(j11Var.f);
    }

    public long getStartMs() {
        return this.a.f;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{this.a, this.b, this.d, Integer.valueOf(this.e), this.c});
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        parcel.writeParcelable(this.a, 0);
        parcel.writeParcelable(this.b, 0);
        parcel.writeParcelable(this.d, 0);
        parcel.writeParcelable(this.c, 0);
        parcel.writeInt(this.e);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public static final long f = u92.a(j11.e(1900, 0).f);
        public static final long g = u92.a(j11.e(2100, 11).f);
        public long a;
        public long b;
        public Long c;
        public int d;
        public DateValidator e;

        public Builder(CalendarConstraints calendarConstraints) {
            this.a = f;
            this.b = g;
            this.e = DateValidatorPointForward.from(Long.MIN_VALUE);
            this.a = calendarConstraints.a.f;
            this.b = calendarConstraints.b.f;
            this.c = Long.valueOf(calendarConstraints.d.f);
            this.d = calendarConstraints.e;
            this.e = calendarConstraints.c;
        }

        public CalendarConstraints build() {
            Bundle bundle = new Bundle();
            bundle.putParcelable("DEEP_COPY_VALIDATOR_KEY", this.e);
            j11 j11VarG = j11.g(this.a);
            j11 j11VarG2 = j11.g(this.b);
            DateValidator dateValidator = (DateValidator) bundle.getParcelable("DEEP_COPY_VALIDATOR_KEY");
            Long l = this.c;
            return new CalendarConstraints(j11VarG, j11VarG2, dateValidator, l == null ? null : j11.g(l.longValue()), this.d);
        }

        public Builder setEnd(long j) {
            this.b = j;
            return this;
        }

        public Builder setFirstDayOfWeek(int i) {
            this.d = i;
            return this;
        }

        public Builder setOpenAt(long j) {
            this.c = Long.valueOf(j);
            return this;
        }

        public Builder setStart(long j) {
            this.a = j;
            return this;
        }

        public Builder setValidator(DateValidator dateValidator) {
            Objects.requireNonNull(dateValidator, "validator cannot be null");
            this.e = dateValidator;
            return this;
        }

        public Builder() {
            this.a = f;
            this.b = g;
            this.e = DateValidatorPointForward.from(Long.MIN_VALUE);
        }
    }
}
