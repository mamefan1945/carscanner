package com.bumptech.glide.load.engine.prefill;

import android.graphics.Bitmap;
import com.bumptech.glide.util.Preconditions;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PreFillType {
    public final int a;
    public final int b;
    public final Bitmap.Config c;
    public final int d;

    static {
        Bitmap.Config config = Bitmap.Config.RGB_565;
    }

    public PreFillType(int i, int i2, Bitmap.Config config, int i3) {
        this.c = (Bitmap.Config) Preconditions.checkNotNull(config, "Config must not be null");
        this.a = i;
        this.b = i2;
        this.d = i3;
    }

    public final boolean equals(Object obj) {
        if (obj instanceof PreFillType) {
            PreFillType preFillType = (PreFillType) obj;
            if (this.b == preFillType.b && this.a == preFillType.a && this.d == preFillType.d && this.c == preFillType.c) {
                return true;
            }
        }
        return false;
    }

    public final int hashCode() {
        return ((this.c.hashCode() + (((this.a * 31) + this.b) * 31)) * 31) + this.d;
    }

    public final String toString() {
        return "PreFillSize{width=" + this.a + ", height=" + this.b + ", config=" + this.c + ", weight=" + this.d + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public final int a;
        public final int b;
        public Bitmap.Config c;
        public int d;

        public Builder(int i, int i2) {
            this.d = 1;
            if (i <= 0) {
                jj1.h("Width must be > 0");
                throw null;
            }
            if (i2 <= 0) {
                jj1.h("Height must be > 0");
                throw null;
            }
            this.a = i;
            this.b = i2;
        }

        public Builder setConfig(Bitmap.Config config) {
            this.c = config;
            return this;
        }

        public Builder setWeight(int i) {
            if (i > 0) {
                this.d = i;
                return this;
            }
            jj1.h("Weight must be > 0");
            return null;
        }

        public Builder(int i) {
            this(i, i);
        }
    }
}
