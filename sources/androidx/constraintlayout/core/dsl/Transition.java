package androidx.constraintlayout.core.dsl;

import defpackage.b2;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Transition {
    public String b;
    public String c;
    public String d;
    public OnSwipe a = null;
    public int e = 400;
    public float f = qf.HUE_RED;
    public final KeyFrames g = new KeyFrames();

    public Transition(String str, String str2) {
        this.b = null;
        this.c = null;
        this.d = null;
        this.b = "default";
        this.d = str;
        this.c = str2;
    }

    public String getId() {
        return this.b;
    }

    public void setDuration(int i) {
        this.e = i;
    }

    public void setFrom(String str) {
        this.d = str;
    }

    public void setId(String str) {
        this.b = str;
    }

    public void setKeyFrames(Keys keys) {
        this.g.add(keys);
    }

    public void setOnSwipe(OnSwipe onSwipe) {
        this.a = onSwipe;
    }

    public void setStagger(float f) {
        this.f = f;
    }

    public void setTo(String str) {
        this.c = str;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(this.b);
        sb.append(":{\nfrom:'");
        sb.append(this.d);
        sb.append("',\nto:'");
        String strS = b2.s(sb, this.c, "',\n");
        if (this.e != 400) {
            strS = b2.r(b2.u(strS, "duration:"), ",\n", this.e);
        }
        if (this.f != qf.HUE_RED) {
            StringBuilder sbU = b2.u(strS, "stagger:");
            sbU.append(this.f);
            sbU.append(",\n");
            strS = sbU.toString();
        }
        if (this.a != null) {
            strS = strS.concat(this.a.toString());
        }
        return strS.concat(this.g.toString()).concat("},\n");
    }

    public Transition(String str, String str2, String str3) {
        this.b = null;
        this.c = null;
        this.d = null;
        this.b = str;
        this.d = str2;
        this.c = str3;
    }
}
