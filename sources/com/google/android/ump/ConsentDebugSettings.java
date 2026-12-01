package com.google.android.ump;

import android.content.Context;
import defpackage.gw;
import defpackage.y23;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConsentDebugSettings {
    public final boolean a;
    public final int b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public final Context b;
        public boolean d;
        public final ArrayList a = new ArrayList();
        public int c = 0;

        public Builder(Context context) {
            this.b = context.getApplicationContext();
        }

        public Builder addTestDeviceHashedId(String str) {
            this.a.add(str);
            return this;
        }

        public ConsentDebugSettings build() {
            boolean z = true;
            if (!gw.w()) {
                if (!this.a.contains(y23.r(this.b)) && !this.d) {
                    z = false;
                }
            }
            return new ConsentDebugSettings(z, this);
        }

        public Builder setDebugGeography(int i) {
            this.c = i;
            return this;
        }

        public Builder setForceTesting(boolean z) {
            this.d = z;
            return this;
        }
    }

    public /* synthetic */ ConsentDebugSettings(boolean z, Builder builder) {
        this.a = z;
        this.b = builder.c;
    }

    public int getDebugGeography() {
        return this.b;
    }

    public boolean isTestDevice() {
        return this.a;
    }
}
