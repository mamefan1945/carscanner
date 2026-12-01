package androidx.vectordrawable.graphics.drawable;

import defpackage.ka2;
import defpackage.ra1;
import defpackage.sa1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class d extends ka2 {
    protected static final int FILL_TYPE_WINDING = 0;
    public String a;
    public int b;
    protected ra1[] mNodes;

    public d(d dVar) {
        this.mNodes = null;
        this.b = 0;
        this.a = dVar.a;
        this.mNodes = sa1.e(dVar.mNodes);
    }

    public ra1[] getPathData() {
        return this.mNodes;
    }

    public String getPathName() {
        return this.a;
    }

    public void setPathData(ra1[] ra1VarArr) {
        if (!sa1.a(this.mNodes, ra1VarArr)) {
            this.mNodes = sa1.e(ra1VarArr);
            return;
        }
        ra1[] ra1VarArr2 = this.mNodes;
        for (int i = 0; i < ra1VarArr.length; i++) {
            ra1VarArr2[i].a = ra1VarArr[i].a;
            int i2 = 0;
            while (true) {
                float[] fArr = ra1VarArr[i].b;
                if (i2 < fArr.length) {
                    ra1VarArr2[i].b[i2] = fArr[i2];
                    i2++;
                }
            }
        }
    }

    public d() {
        this.mNodes = null;
        this.b = 0;
    }
}
