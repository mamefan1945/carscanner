package androidx.car.app.model;

import defpackage.a2;
import defpackage.b2;
import defpackage.d2;
import defpackage.in1;
import defpackage.jj1;
import defpackage.yj;
import defpackage.zj;
import java.util.Collections;
import java.util.Iterator;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class PaneTemplate implements Template {

    @Deprecated
    private final ActionStrip mActionStrip;
    private final Header mHeader;

    @Deprecated
    private final Action mHeaderAction;
    private final Pane mPane;

    @Deprecated
    private final CarText mTitle;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public CarText a;
        public final Pane b;
        public Action c;
        public ActionStrip d;
        public Header e;

        public Builder(Pane pane) {
            Objects.requireNonNull(pane);
            this.b = pane;
        }

        public PaneTemplate build() {
            in1 in1Var = in1.ROW_LIST_CONSTRAINTS_PANE;
            in1Var.getClass();
            Pane pane = this.b;
            int size = pane.getActions().size();
            byte b = in1Var.a;
            if (size > b) {
                jj1.h(b2.j(b, "The number of actions on the pane exceeded the supported max of "));
                return null;
            }
            in1Var.a(pane.getRows());
            d2.ACTIONS_CONSTRAINTS_BODY_WITH_PRIMARY_ACTION.a(pane.getActions());
            return new PaneTemplate(this);
        }

        @Deprecated
        public Builder setActionStrip(ActionStrip actionStrip) {
            d2 d2Var = d2.ACTIONS_CONSTRAINTS_SIMPLE;
            Objects.requireNonNull(actionStrip);
            d2Var.a(actionStrip.getActions());
            this.d = actionStrip;
            return this;
        }

        public Builder setHeader(Header header) {
            if (header.getStartHeaderAction() != null) {
                this.c = header.getStartHeaderAction();
            }
            if (header.getTitle() != null) {
                this.a = header.getTitle();
            }
            if (!header.getEndHeaderActions().isEmpty()) {
                a2 a2Var = new a2();
                Iterator<Action> it = header.getEndHeaderActions().iterator();
                while (it.hasNext()) {
                    a2Var.a(it.next());
                }
                this.d = a2Var.b();
            }
            this.e = header;
            return this;
        }

        @Deprecated
        public Builder setHeaderAction(Action action) {
            d2 d2Var = d2.ACTIONS_CONSTRAINTS_HEADER;
            Objects.requireNonNull(action);
            d2Var.a(Collections.singletonList(action));
            this.c = action;
            return this;
        }

        @Deprecated
        public Builder setTitle(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            CarText carTextCreate = CarText.create(charSequence);
            this.a = carTextCreate;
            zj.TEXT_AND_ICON.b(carTextCreate);
            return this;
        }
    }

    public PaneTemplate(Builder builder) {
        this.mTitle = builder.a;
        this.mPane = builder.b;
        this.mHeaderAction = builder.c;
        this.mActionStrip = builder.d;
        this.mHeader = builder.e;
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof PaneTemplate)) {
            return false;
        }
        PaneTemplate paneTemplate = (PaneTemplate) obj;
        return Objects.equals(this.mTitle, paneTemplate.mTitle) && Objects.equals(this.mPane, paneTemplate.mPane) && Objects.equals(this.mHeaderAction, paneTemplate.mHeaderAction) && Objects.equals(this.mActionStrip, paneTemplate.mActionStrip) && Objects.equals(this.mHeader, paneTemplate.mHeader);
    }

    @Deprecated
    public ActionStrip getActionStrip() {
        return this.mActionStrip;
    }

    public Header getHeader() {
        Header header = this.mHeader;
        if (header != null) {
            return header;
        }
        if (this.mTitle == null && this.mHeaderAction == null && this.mActionStrip == null) {
            return null;
        }
        Header.Builder builder = new Header.Builder();
        CarText carText = this.mTitle;
        if (carText != null) {
            builder.setTitle(carText);
        }
        Action action = this.mHeaderAction;
        if (action != null) {
            builder.setStartHeaderAction(action);
        }
        ActionStrip actionStrip = this.mActionStrip;
        if (actionStrip != null) {
            Iterator<Action> it = actionStrip.getActions().iterator();
            while (it.hasNext()) {
                builder.addEndHeaderAction(it.next());
            }
        }
        return builder.build();
    }

    @Deprecated
    public Action getHeaderAction() {
        return this.mHeaderAction;
    }

    public Pane getPane() {
        Pane pane = this.mPane;
        Objects.requireNonNull(pane);
        return pane;
    }

    @Deprecated
    public CarText getTitle() {
        return this.mTitle;
    }

    public int hashCode() {
        return Objects.hash(this.mTitle, this.mPane, this.mHeaderAction, this.mActionStrip, this.mHeader);
    }

    public String toString() {
        return "PaneTemplate";
    }

    private PaneTemplate() {
        this.mTitle = null;
        this.mPane = null;
        this.mHeaderAction = null;
        this.mActionStrip = null;
        this.mHeader = null;
    }
}
