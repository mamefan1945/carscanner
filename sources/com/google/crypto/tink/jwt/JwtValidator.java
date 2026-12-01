package com.google.crypto.tink.jwt;

import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import defpackage.jj1;
import java.time.Clock;
import java.time.Duration;
import java.util.ArrayList;
import java.util.Optional;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class JwtValidator {
    public static final Duration j = Duration.ofMinutes(10);
    public final Optional a;
    public final boolean b;
    public final Optional c;
    public final boolean d;
    public final Optional e;
    public final boolean f;
    public final boolean g;
    public final boolean h;
    public final Duration i;

    public JwtValidator(Builder builder) {
        this.a = builder.a;
        this.b = builder.b;
        this.c = builder.c;
        this.d = builder.d;
        this.e = builder.e;
        this.f = builder.f;
        this.g = builder.g;
        this.h = builder.h;
        this.i = builder.i;
    }

    public static Builder newBuilder() {
        return new Builder(0);
    }

    public final String toString() {
        ArrayList arrayList = new ArrayList();
        if (this.a.isPresent()) {
            arrayList.add("expectedTypeHeader=" + ((String) this.a.get()));
        }
        if (this.b) {
            arrayList.add("ignoreTypeHeader");
        }
        if (this.c.isPresent()) {
            arrayList.add("expectedIssuer=" + ((String) this.c.get()));
        }
        if (this.d) {
            arrayList.add("ignoreIssuer");
        }
        if (this.e.isPresent()) {
            arrayList.add("expectedAudience=" + ((String) this.e.get()));
        }
        if (this.f) {
            arrayList.add("ignoreAudiences");
        }
        if (this.g) {
            arrayList.add("allowMissingExpiration");
        }
        if (this.h) {
            arrayList.add("expectIssuedInThePast");
        }
        if (!this.i.isZero()) {
            arrayList.add("clockSkew=" + this.i);
        }
        StringBuilder sb = new StringBuilder("JwtValidator{");
        int size = arrayList.size();
        String str = "";
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            sb.append(str);
            sb.append((String) obj);
            str = ",";
        }
        sb.append("}");
        return sb.toString();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Optional a;
        public boolean b;
        public Optional c;
        public boolean d;
        public Optional e;
        public boolean f;
        public boolean g;
        public boolean h;
        public Duration i;

        private Builder() {
            Clock.systemUTC();
            this.i = Duration.ZERO;
            this.a = Optional.empty();
            this.b = false;
            this.c = Optional.empty();
            this.d = false;
            this.e = Optional.empty();
            this.f = false;
            this.g = false;
            this.h = false;
        }

        public Builder allowMissingExpiration() {
            this.g = true;
            return this;
        }

        public JwtValidator build() {
            if (this.b && this.a.isPresent()) {
                jj1.h("ignoreTypeHeader() and expectedTypeHeader() cannot be used together.");
                return null;
            }
            if (this.d && this.c.isPresent()) {
                jj1.h("ignoreIssuer() and expectedIssuer() cannot be used together.");
                return null;
            }
            if (!this.f || !this.e.isPresent()) {
                return new JwtValidator(this);
            }
            jj1.h("ignoreAudiences() and expectedAudience() cannot be used together.");
            return null;
        }

        public Builder expectAudience(String str) {
            if (str != null) {
                this.e = Optional.of(str);
                return this;
            }
            cs.h("audience cannot be null");
            return null;
        }

        public Builder expectIssuedInThePast() {
            this.h = true;
            return this;
        }

        public Builder expectIssuer(String str) {
            if (str != null) {
                this.c = Optional.of(str);
                return this;
            }
            cs.h("issuer cannot be null");
            return null;
        }

        public Builder expectTypeHeader(String str) {
            if (str != null) {
                this.a = Optional.of(str);
                return this;
            }
            cs.h("typ header cannot be null");
            return null;
        }

        public Builder ignoreAudiences() {
            this.f = true;
            return this;
        }

        public Builder ignoreIssuer() {
            this.d = true;
            return this;
        }

        public Builder ignoreTypeHeader() {
            this.b = true;
            return this;
        }

        public Builder setClock(Clock clock) {
            if (clock != null) {
                return this;
            }
            cs.h("clock cannot be null");
            return null;
        }

        public Builder setClockSkew(Duration duration) {
            if (duration.compareTo(JwtValidator.j) <= 0) {
                this.i = duration;
                return this;
            }
            jj1.h("Clock skew too large, max is 10 minutes");
            return null;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
