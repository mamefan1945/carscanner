package com.bumptech.glide.load.engine.cache;

import android.app.ActivityManager;
import android.content.Context;
import android.os.Build;
import android.text.format.Formatter;
import android.util.DisplayMetrics;
import android.util.Log;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.bumptech.glide.util.Preconditions;
import defpackage.gv0;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MemorySizeCalculator {
    public final int a;
    public final int b;
    public final int c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public static final int i;
        public final Context a;
        public final ActivityManager b;
        public final gv0 c;
        public float e;
        public float d = 2.0f;
        public float f = 0.4f;
        public float g = 0.33f;
        public int h = 4194304;

        static {
            i = Build.VERSION.SDK_INT < 26 ? 4 : 1;
        }

        public Builder(Context context) {
            this.e = i;
            this.a = context;
            ActivityManager activityManager = (ActivityManager) context.getSystemService("activity");
            this.b = activityManager;
            this.c = new gv0((Object) context.getResources().getDisplayMetrics(), (byte) 29);
            if (Build.VERSION.SDK_INT < 26 || !activityManager.isLowRamDevice()) {
                return;
            }
            this.e = qf.HUE_RED;
        }

        public MemorySizeCalculator build() {
            return new MemorySizeCalculator(this);
        }

        public Builder setArrayPoolSize(int i2) {
            this.h = i2;
            return this;
        }

        public Builder setBitmapPoolScreens(float f) {
            Preconditions.checkArgument(f >= qf.HUE_RED, "Bitmap pool screens must be greater than or equal to 0");
            this.e = f;
            return this;
        }

        public Builder setLowMemoryMaxSizeMultiplier(float f) {
            Preconditions.checkArgument(f >= qf.HUE_RED && f <= 1.0f, "Low memory max size multiplier must be between 0 and 1");
            this.g = f;
            return this;
        }

        public Builder setMaxSizeMultiplier(float f) {
            Preconditions.checkArgument(f >= qf.HUE_RED && f <= 1.0f, "Size multiplier must be between 0 and 1");
            this.f = f;
            return this;
        }

        public Builder setMemoryCacheScreens(float f) {
            Preconditions.checkArgument(f >= qf.HUE_RED, "Memory cache screens must be greater than or equal to 0");
            this.d = f;
            return this;
        }
    }

    public MemorySizeCalculator(Builder builder) {
        Context context = builder.a;
        ActivityManager activityManager = builder.b;
        boolean zIsLowRamDevice = activityManager.isLowRamDevice();
        int i = builder.h;
        i = zIsLowRamDevice ? i / 2 : i;
        this.c = i;
        int iRound = Math.round(activityManager.getMemoryClass() * AccessibilityNodeInfoCompat.ACTION_DISMISS * (activityManager.isLowRamDevice() ? builder.g : builder.f));
        DisplayMetrics displayMetrics = (DisplayMetrics) builder.c.b;
        float f = displayMetrics.widthPixels * displayMetrics.heightPixels * 4;
        int iRound2 = Math.round(builder.e * f);
        int iRound3 = Math.round(f * builder.d);
        int i2 = iRound - i;
        int i3 = iRound3 + iRound2;
        if (i3 <= i2) {
            this.b = iRound3;
            this.a = iRound2;
        } else {
            float f2 = i2;
            float f3 = builder.e;
            float f4 = builder.d;
            float f5 = f2 / (f3 + f4);
            int iRound4 = Math.round(f4 * f5);
            this.b = iRound4;
            int iRound5 = Math.round(f5 * builder.e);
            this.a = iRound5;
            iRound3 = iRound4;
            iRound2 = iRound5;
        }
        if (Log.isLoggable("MemorySizeCalculator", 3)) {
            StringBuilder sb = new StringBuilder("Calculation complete, Calculated memory cache size: ");
            sb.append(Formatter.formatFileSize(context, iRound3));
            sb.append(", pool size: ");
            sb.append(Formatter.formatFileSize(context, iRound2));
            sb.append(", byte array size: ");
            sb.append(Formatter.formatFileSize(context, i));
            sb.append(", memory class limited? ");
            sb.append(i3 > iRound);
            sb.append(", max size: ");
            sb.append(Formatter.formatFileSize(context, iRound));
            sb.append(", memoryClass: ");
            sb.append(activityManager.getMemoryClass());
            sb.append(", isLowMemoryDevice: ");
            sb.append(activityManager.isLowRamDevice());
            Log.d("MemorySizeCalculator", sb.toString());
        }
    }

    public int getArrayPoolSizeInBytes() {
        return this.c;
    }

    public int getBitmapPoolSize() {
        return this.a;
    }

    public int getMemoryCacheSize() {
        return this.b;
    }
}
