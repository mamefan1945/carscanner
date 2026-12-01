package androidx.car.app.model;

import defpackage.d2;
import defpackage.my1;
import defpackage.to;
import defpackage.yj;
import defpackage.zj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class Header {
    private final List<Action> mEndHeaderActions;
    private final Action mStartHeaderAction;
    private final CarText mTitle;

    public Header(Builder builder) {
        this.mTitle = builder.c;
        this.mStartHeaderAction = builder.b;
        this.mEndHeaderActions = to.a(builder.a);
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof Header)) {
            return false;
        }
        Header header = (Header) obj;
        return Objects.equals(this.mTitle, header.mTitle) && Objects.equals(this.mEndHeaderActions, header.mEndHeaderActions) && Objects.equals(this.mStartHeaderAction, header.mStartHeaderAction);
    }

    public List<Action> getEndHeaderActions() {
        return this.mEndHeaderActions;
    }

    public Action getStartHeaderAction() {
        return this.mStartHeaderAction;
    }

    public CarText getTitle() {
        return this.mTitle;
    }

    public int hashCode() {
        return Objects.hash(this.mTitle, this.mEndHeaderActions, this.mStartHeaderAction);
    }

    public String toString() {
        return "Header: " + this.mTitle;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final ArrayList a = new ArrayList();
        public Action b;
        public CarText c;

        public Builder addEndHeaderAction(Action action) {
            Objects.requireNonNull(action);
            this.a.add(action);
            return this;
        }

        public Header build() {
            if (!CarText.isNullOrEmpty(this.c) || this.b != null) {
                return new Header(this);
            }
            my1.k("Either the title or start header action must be set");
            return null;
        }

        public Builder setStartHeaderAction(Action action) {
            d2 d2Var = d2.ACTIONS_CONSTRAINTS_HEADER;
            Objects.requireNonNull(action);
            d2Var.a(Collections.singletonList(action));
            this.b = action;
            return this;
        }

        public Builder setTitle(CarText carText) {
            Objects.requireNonNull(carText);
            this.c = carText;
            zj.TEXT_ONLY.b(carText);
            return this;
        }

        public Builder setTitle(CharSequence charSequence) {
            return setTitle(CarText.create(charSequence));
        }
    }

    private Header() {
        this.mTitle = null;
        this.mStartHeaderAction = null;
        this.mEndHeaderActions = new ArrayList();
    }
}
