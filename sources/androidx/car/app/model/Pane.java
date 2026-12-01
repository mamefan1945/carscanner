package androidx.car.app.model;

import defpackage.my1;
import defpackage.to;
import defpackage.yj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class Pane {
    private final List<Action> mActionList;
    private final CarIcon mImage;
    private final boolean mIsLoading;
    private final List<Row> mRows;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final ArrayList a = new ArrayList();
        public final ArrayList b = new ArrayList();
        public boolean c;
        public CarIcon d;

        public Builder addAction(Action action) {
            Objects.requireNonNull(action);
            this.b.add(action);
            return this;
        }

        public Builder addRow(Row row) {
            Objects.requireNonNull(row);
            this.a.add(row);
            return this;
        }

        public Pane build() {
            if ((this.a.size() > 0) != this.c) {
                return new Pane(this);
            }
            my1.k("The pane is set to loading but is not empty, or vice versa");
            return null;
        }

        public Builder setImage(CarIcon carIcon) {
            Objects.requireNonNull(carIcon);
            this.d = carIcon;
            return this;
        }

        public Builder setLoading(boolean z) {
            this.c = z;
            return this;
        }
    }

    public Pane(Builder builder) {
        this.mRows = to.a(builder.a);
        this.mActionList = to.a(builder.b);
        this.mImage = builder.d;
        this.mIsLoading = builder.c;
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof Pane)) {
            return false;
        }
        Pane pane = (Pane) obj;
        return this.mIsLoading == pane.mIsLoading && Objects.equals(this.mActionList, pane.mActionList) && Objects.equals(this.mRows, pane.mRows) && Objects.equals(this.mImage, pane.mImage);
    }

    public List<Action> getActions() {
        List<Action> list = this.mActionList;
        return list != null ? list : Collections.EMPTY_LIST;
    }

    public CarIcon getImage() {
        return this.mImage;
    }

    public List<Row> getRows() {
        List<Row> list = this.mRows;
        return list != null ? list : Collections.EMPTY_LIST;
    }

    public int hashCode() {
        return Objects.hash(this.mRows, this.mActionList, Boolean.valueOf(this.mIsLoading), this.mImage);
    }

    public boolean isLoading() {
        return this.mIsLoading;
    }

    public String toString() {
        StringBuilder sb = new StringBuilder("[ rows: ");
        List<Row> list = this.mRows;
        sb.append(list != null ? list.toString() : null);
        sb.append(", action list: ");
        sb.append(this.mActionList);
        sb.append("]");
        return sb.toString();
    }

    private Pane() {
        List list = Collections.EMPTY_LIST;
        this.mRows = list;
        this.mActionList = list;
        this.mIsLoading = false;
        this.mImage = null;
    }
}
