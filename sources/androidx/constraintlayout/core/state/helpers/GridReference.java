package androidx.constraintlayout.core.state.helpers;

import androidx.constraintlayout.core.state.HelperReference;
import androidx.constraintlayout.core.state.State;
import androidx.constraintlayout.core.utils.GridCore;
import androidx.constraintlayout.core.widgets.HelperWidget;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GridReference extends HelperReference {
    public GridCore O;
    public int P;
    public int Q;
    public int R;
    public int S;
    public int T;
    public int U;
    public int V;
    public float W;
    public float X;
    public String Y;
    public String Z;
    public String a0;
    public String b0;
    public int c0;

    public GridReference(State state, State.Helper helper) {
        super(state, helper);
        this.P = 0;
        this.Q = 0;
        this.R = 0;
        this.S = 0;
        if (helper == State.Helper.ROW) {
            this.U = 1;
        } else if (helper == State.Helper.COLUMN) {
            this.V = 1;
        }
    }

    @Override // androidx.constraintlayout.core.state.HelperReference, androidx.constraintlayout.core.state.ConstraintReference, androidx.constraintlayout.core.state.Reference
    public final void apply() {
        getHelperWidget();
        this.O.setOrientation(this.T);
        int i = this.U;
        if (i != 0) {
            this.O.setRows(i);
        }
        int i2 = this.V;
        if (i2 != 0) {
            this.O.setColumns(i2);
        }
        float f = this.W;
        if (f != qf.HUE_RED) {
            this.O.setHorizontalGaps(f);
        }
        float f2 = this.X;
        if (f2 != qf.HUE_RED) {
            this.O.setVerticalGaps(f2);
        }
        String str = this.Y;
        if (str != null && !str.isEmpty()) {
            this.O.setRowWeights(this.Y);
        }
        String str2 = this.Z;
        if (str2 != null && !str2.isEmpty()) {
            this.O.setColumnWeights(this.Z);
        }
        String str3 = this.a0;
        if (str3 != null && !str3.isEmpty()) {
            this.O.setSpans(this.a0);
        }
        String str4 = this.b0;
        if (str4 != null && !str4.isEmpty()) {
            this.O.setSkips(this.b0);
        }
        this.O.setFlags(this.c0);
        this.O.setPaddingStart(this.P);
        this.O.setPaddingEnd(this.Q);
        this.O.setPaddingTop(this.R);
        this.O.setPaddingBottom(this.S);
        applyBase();
    }

    public String getColumnWeights() {
        return this.Z;
    }

    public int getColumnsSet() {
        return this.V;
    }

    public int getFlags() {
        return this.c0;
    }

    @Override // androidx.constraintlayout.core.state.HelperReference
    public final HelperWidget getHelperWidget() {
        GridCore gridCore = this.O;
        if (gridCore != null) {
            return gridCore;
        }
        GridCore gridCore2 = new GridCore();
        this.O = gridCore2;
        return gridCore2;
    }

    public float getHorizontalGaps() {
        return this.W;
    }

    public int getOrientation() {
        return this.T;
    }

    public int getPaddingBottom() {
        return this.S;
    }

    public int getPaddingEnd() {
        return this.Q;
    }

    public int getPaddingStart() {
        return this.P;
    }

    public int getPaddingTop() {
        return this.R;
    }

    public String getRowWeights() {
        return this.Y;
    }

    public int getRowsSet() {
        return this.U;
    }

    public String getSkips() {
        return this.b0;
    }

    public String getSpans() {
        return this.a0;
    }

    public float getVerticalGaps() {
        return this.X;
    }

    public void setColumnWeights(String str) {
        this.Z = str;
    }

    public void setColumnsSet(int i) {
        if (super.getType() == State.Helper.ROW) {
            return;
        }
        this.V = i;
    }

    public void setFlags(String str) {
        if (str.isEmpty()) {
            return;
        }
        String[] strArrSplit = str.split("\\|");
        this.c0 = 0;
        for (String str2 : strArrSplit) {
            String lowerCase = str2.toLowerCase();
            lowerCase.getClass();
            if (lowerCase.equals("subgridbycolrow")) {
                this.c0 |= 1;
            } else if (lowerCase.equals("spansrespectwidgetorder")) {
                this.c0 |= 2;
            }
        }
    }

    @Override // androidx.constraintlayout.core.state.HelperReference
    public final void setHelperWidget(HelperWidget helperWidget) {
        if (helperWidget instanceof GridCore) {
            this.O = (GridCore) helperWidget;
        } else {
            this.O = null;
        }
    }

    public void setHorizontalGaps(float f) {
        this.W = f;
    }

    public void setOrientation(int i) {
        this.T = i;
    }

    public void setPaddingBottom(int i) {
        this.S = i;
    }

    public void setPaddingEnd(int i) {
        this.Q = i;
    }

    public void setPaddingStart(int i) {
        this.P = i;
    }

    public void setPaddingTop(int i) {
        this.R = i;
    }

    public void setRowWeights(String str) {
        this.Y = str;
    }

    public void setRowsSet(int i) {
        if (super.getType() == State.Helper.COLUMN) {
            return;
        }
        this.U = i;
    }

    public void setSkips(String str) {
        this.b0 = str;
    }

    public void setSpans(String str) {
        this.a0 = str;
    }

    public void setVerticalGaps(float f) {
        this.X = f;
    }

    public void setFlags(int i) {
        this.c0 = i;
    }
}
